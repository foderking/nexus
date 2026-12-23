using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Nexus.Core.Authentication.Abstractions;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Authentication;

public class ExternalLoginService(
    NexusDbContext dbContext, TimeProvider timeProvider, 
    IIdentityProviderValidator providerValidationService,
    IClaimExtractor claimsExtractor
    )
{
    public async Task<NexusResult<ExternalLoginResult, ExternalLoginError>> InitiateLoginAsync(ExternalLoginModel model, CancellationToken cancellationToken) {
        var tenantIdentityProvider = await dbContext.ReadOnly<TenantIdentityProvider>()
            .Where(x => 
                x.Tenant!.Slug == model.TenantSlug && x.Enabled && 
                x.Tenant.Status == TenantStatus.Active && 
                x.IdentityProvider!.ProviderType == model.ProviderType 
            )
            .Select(x => new { x.Id, x.Configuration, x.IdentityProvider!.Scheme })
            .SingleOrDefaultAsync(cancellationToken);

        if (tenantIdentityProvider is null)
            return new Failure<ExternalLoginError>(ExternalLoginError.ValidTenantNotFound.Instance);

        if (tenantIdentityProvider.Configuration is null)
            return new Failure<ExternalLoginError>(ExternalLoginError.ConfigurationInvalid.Instance);

        var returnPath = model.ReturnPath is not null && RedirectHttpResult.IsLocalUrl(model.ReturnPath) ? model.ReturnPath : "/";
        var timeNow = timeProvider.GetUtcNow();

        var authAttempt = new AuthenticationAttempt
        {
            TenantIdentityProviderId = tenantIdentityProvider.Id,
            Scheme = tenantIdentityProvider.Scheme,
            CreatedAt = timeNow,
            ExpiresAt = timeNow.AddMinutes(AuthenticationAttempt.EXPIRY_IN_MINUTES),
            Status = AuthenticationStatus.Pending,
            IpAddress = model.IpAddress,
            ProviderConfiguration = tenantIdentityProvider.Configuration
        };

        dbContext.Set<AuthenticationAttempt>().Add(authAttempt);

        await dbContext.SaveChangesAsync(cancellationToken);
        
        return new ExternalLoginResult(authAttempt.Id, tenantIdentityProvider.Scheme, returnPath);
    }

    //  Checks if authentication attempt is valid
    public async Task<NexusOption<AuthenticationResult>> ValidateLoginAsync(Guid attemptId, string issuer, ClaimsPrincipal principal, string scheme, CancellationToken cancellationToken) {
        //TODO clean up service for attempts stuck on processing
        var timeNow = timeProvider.GetUtcNow();
        
        // atomically claim attempt if valid & mark if expired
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
            .Where(x => x.Id == attemptId && x.Status == AuthenticationStatus.Processing)
            .Select(x => 
                new {x.Status, x.Scheme, x.ProviderConfiguration, x.TenantIdentityProvider!.TenantId,
                    x.TenantIdentityProvider!.IdentityProvider!.ProviderType}
            )
            .SingleOrDefaultAsync(cancellationToken);

        // attempt expired
        if (attempt is null)
            return None.Instance;

        // check if tenant and token claims are valid
        var claimsRes = claimsExtractor.Extract(principal);
        var tenantValid = attempt.ProviderConfiguration is not null 
              && providerValidationService.Validate(attempt.ProviderType, principal, attempt.ProviderConfiguration);
        
        var attemptValid = attempt.Scheme == scheme && claimsRes.IsSome && tenantValid;
            
        // update attempt status if tenant or claims are invalid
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

        
        return affected == 1 && attemptValid  && claimsRes is Some<ClaimsResult>(var claimResult)
            ?  new Some<AuthenticationResult>(
                new (
                    Issuer: issuer,
                    Subject: claimResult.Subject,
                    Email: claimResult.Email,
                    Name: claimResult.Name,
                    TenantId: attempt.TenantId,
                    AttemptId: attemptId
                )
            ) 
            : None.Instance;
    }
}