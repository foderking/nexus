using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Nexus.Core.Models;
using Nexus.Core.Settings;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;
using Npgsql;

namespace Nexus.Core.Authentication;

public class ApplicationSessionService(NexusDbContext dbContext, TimeProvider timeProvider, IOptions<CookieSettings> cookieSettings)
{
    //TODO record session revocation, tenant switching.
    public async Task<NexusOption<Guid>> CreateSessionAsync(Guid tenantUserId, Guid attemptId, CancellationToken cancellationToken) {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        
        var currentTime = timeProvider.GetUtcNow();
        // deactivate old session
        await dbContext.Set<Session>()
            .Where(x => 
                x.TenantUserId == tenantUserId && x.Status == SessionStatus.Active
            )
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Status, SessionStatus.Inactive
                ),
                cancellationToken
            );

        var newSession = new Session
        {
            TenantUserId = tenantUserId,
            Status = SessionStatus.Active,
            CreatedAt = currentTime,
            LastActivityAt = currentTime,
            AuthenticationAttemptId = attemptId,
            ExpiresAt = currentTime.AddDays(
                cookieSettings.Value.MaximumExpiryInDays
            )
        };

        try {
            dbContext.Add(newSession);
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        // voilation of single active session constraint
        catch  (DbUpdateException ex)
            when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation }) {
            await transaction.RollbackAsync(cancellationToken);
            return NexusOption<Guid>.None.Instance;
        }

        return newSession.Id;
    }

    public async Task RevokeSessionAsync(Guid tenantUserId, CancellationToken cancellationToken) {
        var currentTime = timeProvider.GetUtcNow();
        
        await dbContext.Set<Session>()
            .Where(x => 
                x.TenantUserId == tenantUserId && x.Status == SessionStatus.Active
            )
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        x => x.Status, SessionStatus.Revoked
                    )
                    .SetProperty(
                        x => x.RevokedAt, currentTime
                    ),
                cancellationToken
            );
    }

    public async Task<bool> ValidateSessionAsync(Guid sessionId, CancellationToken cancellationToken) {
        var timeNow = timeProvider.GetUtcNow();
        
        // check if active and automatically change status of expired sessions
        return (await dbContext.Database
            .SqlQueryRaw<bool>(@"
                update id.session s
                set status = 
                    case 
                    -- session expires (expire)
                    when {0} >= expires_at 
                        then {1}::session_status -- session expires
                    -- valid session    
                    when tu.status = {5}::tenant_user_status 
                    and u.status = {6}::user_status
                        then status
                    -- user or tenant membership not active (revoke)
                    else {4}::session_status end
                output 
                    case 
                    when {0} < DELETED.expires_at 
                    then true 
                    else false end
                join id.tenant_user tu on tu.id = s.tenant_user_id              
                join id.tenant t on t.id = tu.tenant_id
                join td.user u on u.id = tu.user_id               
                where id = {2} and status = {3}::session_status", 
                timeNow, SessionStatus.Expired, sessionId, SessionStatus.Active, SessionStatus.Revoked,
                TenantUserStatus.Active, UserStatus.Active)
            .ToListAsync(cancellationToken))
            .SingleOrDefault();
    }
}