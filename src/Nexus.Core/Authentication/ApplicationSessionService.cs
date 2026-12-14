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
                setters => 
                    setters.SetProperty(
                        x => x.Status, SessionStatus.Inactive
                    )
                    .SetProperty(
                        x => x.RevokedAt, currentTime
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
            return None.Instance;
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
        //LATER: cache every N minutes
        var timeNow = timeProvider.GetUtcNow();
        // get current session
        var currentSessionTime = await dbContext.ReadOnly<Session>()
            .Where(x =>
                x.Id == sessionId
                && x.Status == SessionStatus.Active
                && x.TenantUser!.Status == TenantUserStatus.Active
                && x.TenantUser!.Tenant!.Status == TenantStatus.Active
                && x.TenantUser!.User!.Status == UserStatus.Active
            )
            .Select(x => (DateTimeOffset?) x.ExpiresAt)
            .SingleOrDefaultAsync(cancellationToken);
        // session not active
        if (currentSessionTime is null) return false;
        // valid session
        if (timeNow < currentSessionTime)
            return true;
        // current session as expired
        await dbContext.Set<Session>()
            .Where(x => x.Id == sessionId && x.Status == SessionStatus.Active)
            .ExecuteUpdateAsync(
                setter =>
                    setter.SetProperty(x => x.Status, SessionStatus.Expired),
                cancellationToken
            );
        return false;
    }
}