using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Authentication;

public class ExternalLoginService(NexusDbContext dbContext, TimeProvider timeProvider, IdentityProviderValidator providerValidationService)
{
    public async Task<NexusResult<ExternalLoginResult, GenericError>> InitiateLoginAsync(ExternalLoginModel model, CancellationToken cancellationToken) {
        var tenantIdentityProvider = await dbContext.ReadOnly<TenantIdentityProvider>()
            .Where(x => 
                x.Tenant!.Slug == model.TenantSlug && x.Enabled && 
                x.Tenant.Status == TenantStatus.Active && 
                x.IdentityProvider!.ProviderType == model.ProviderType 
            )
            .Select(x => new { x.Id, x.Configuration, x.IdentityProvider!.Scheme })
            .SingleOrDefaultAsync(cancellationToken);
        
        if (tenantIdentityProvider is null)
            return new GenericError("Invalid provider");
        
        if (tenantIdentityProvider.Configuration is null)
            return new GenericError("Invalid provider configuration");

        var returnPath = model.ReturnPath is not null && RedirectHttpResult.IsLocalUrl(model.ReturnPath) ? model.ReturnPath : "/";
        var timeNow = timeProvider.GetUtcNow();

        var authAttempt = new AuthenticationAttempt
        {
            TenantIdentityProviderId = tenantIdentityProvider.Id,
            Scheme = tenantIdentityProvider.Scheme,
            CreatedAt = timeNow,
            ExpiresAt = timeNow.AddMinutes(5),
            Status = AuthenticationStatus.Pending,
            IpAddress = model.IpAddress,
            ProviderConfiguration = tenantIdentityProvider.Configuration
        };

        dbContext.Set<AuthenticationAttempt>().Add(authAttempt);

        await dbContext.SaveChangesAsync(cancellationToken);
        
        return new ExternalLoginResult(authAttempt.Id, tenantIdentityProvider.Scheme, returnPath);
    }

    /// <summary>
    ///  Checks if authentication attempt is valid
    /// </summary>
    /// <param name="attemptId"></param>
    /// <param name="principal"></param>
    /// <param name="scheme"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<NexusOption<Guid>> ValidateLoginAsync(Guid attemptId, ClaimsPrincipal principal, string scheme, CancellationToken cancellationToken) {
        var timeNow = timeProvider.GetUtcNow();
        
        // atomically claim attempt if valid or mark expired attempt
        var affected = await dbContext
            .Set<AuthenticationAttempt>()
            .Where(x =>
                x.Id == attemptId &&
                x.Status == AuthenticationStatus.Pending
            )
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.Status, 
                    x => timeNow < x.ExpiresAt 
                        ? AuthenticationStatus.Processing 
                        : AuthenticationStatus.Expired 
                ),
                cancellationToken
            );

        // id doesn't exist or isn't pending
        if (affected == 0)
            return None.Instance;
        
        var attempt = await dbContext.ReadOnly<AuthenticationAttempt>()
            .Where(x => x.Id == attemptId)
            .Select(x => 
                new {x.Status, x.Scheme, x.ProviderConfiguration, x.TenantIdentityProvider!.TenantId,
                    x.TenantIdentityProvider!.IdentityProvider!.ProviderType}
            )
            .SingleOrDefaultAsync(cancellationToken);

        if (attempt is null || attempt.Status != AuthenticationStatus.Processing || attempt.ProviderConfiguration is null)
            return None.Instance;

        var attemptValid = attempt.Scheme == scheme &&
            providerValidationService.Validate(attempt.ProviderType, principal, attempt.ProviderConfiguration);
        
        affected = await dbContext.Set<AuthenticationAttempt>()
            .Where(x =>
                x.Id == attemptId &&
                x.Status == AuthenticationStatus.Processing)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(
                        x => x.Status,
                        attemptValid ? AuthenticationStatus.Completed : AuthenticationStatus.Failed
                    )
                    .SetProperty(x => x.CompletedAt, timeNow),
                cancellationToken);

        return affected == 1 && attemptValid
            ?  new Some<Guid>(attempt.TenantId) : None.Instance;
    }
}