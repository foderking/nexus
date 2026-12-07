using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Nexus.Core.Models;
using Nexus.Core.Services.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;

namespace Nexus.Core.Services;

public class ExternalLoginService(NexusDbContext dbContext, TimeProvider timeProvider)
{
    public async Task<NexusResult<ExternalLoginResult, GenericError>> InitiateLogin(ExternalLoginModel model, CancellationToken cancellationToken) {
        var tenantIdentityProvider = await dbContext.Set<TenantIdentityProvider>()
            .Where(x => x.Tenant!.Slug == model.TenantSlug && x.IdentityProvider!.ProviderType == model.ProviderType)
            .Select(x => new { x.Id, x.Issuer, x.ClientId, x.Domain, x.IdentityProvider!.Scheme })
            .FirstOrDefaultAsync(cancellationToken);
        
        if (tenantIdentityProvider is null)
            return new GenericError("Invalid provider");

        var returnPath = model.ReturnPath is not null && RedirectHttpResult.IsLocalUrl(model.ReturnPath) ? model.ReturnPath : "/";
        var timeNow = timeProvider.GetUtcNow();

        var authAttempt = new AuthenticationAttempt
        {
            TenantIdentityProviderId = tenantIdentityProvider.Id,
            Issuer = tenantIdentityProvider.Issuer,
            ClientId = tenantIdentityProvider.ClientId,
            Domain = tenantIdentityProvider.Domain,
            Scheme = tenantIdentityProvider.Scheme,
            CreatedAt = timeNow,
            ExpiredAt = timeNow.AddMinutes(5)
        };

        await dbContext.Set<AuthenticationAttempt>()
            .AddAsync(authAttempt, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        
        return new ExternalLoginResult(authAttempt.Id, tenantIdentityProvider.Scheme, returnPath);
    }
}