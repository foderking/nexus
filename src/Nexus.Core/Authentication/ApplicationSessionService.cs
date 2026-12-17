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
        var currentTime = timeProvider.GetUtcNow();
        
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

        dbContext.Add(newSession);
        await dbContext.SaveChangesAsync(cancellationToken);

        return newSession.Id;
    }

    public async Task RevokeSessionAsync(Guid sessionId, CancellationToken cancellationToken) {
        await dbContext.Set<Session>()
            .Where(x => 
                x.Id == sessionId && x.Status == SessionStatus.Active
            )
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        x => x.Status, SessionStatus.Revoked
                    )
                    .SetProperty(
                        x => x.RevokedAt, timeProvider.GetUtcNow()
                    ),
                cancellationToken
            );
    }
    
    public async Task RevokeAllSessionsAsync(Guid tenantUserId, CancellationToken cancellationToken) {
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
                        x => x.RevokedAt, timeProvider.GetUtcNow()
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