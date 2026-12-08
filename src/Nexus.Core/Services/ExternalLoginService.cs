using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Nexus.Core.Models;
using Nexus.Core.Services.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Services;

public class ExternalLoginService(NexusDbContext dbContext, TimeProvider timeProvider)
{
    public async Task<NexusResult<ExternalLoginResult, GenericError>> InitiateLogin(ExternalLoginModel model, CancellationToken cancellationToken) {
        var tenantIdentityProvider = await dbContext.Read<TenantIdentityProvider>()
            .Where(x => 
                x.Tenant!.Slug == model.TenantSlug && x.Enabled && 
                x.IdentityProvider!.ProviderType == model.ProviderType
            )
            .Select(x => new { x.Id, x.Configuration, x.IdentityProvider!.Scheme })
            .SingleOrDefaultAsync(cancellationToken);
        
        if (tenantIdentityProvider is null)
            return new GenericError("Invalid provider");

        var returnPath = model.ReturnPath is not null && RedirectHttpResult.IsLocalUrl(model.ReturnPath) ? model.ReturnPath : "/";
        var timeNow = timeProvider.GetUtcNow();

        var authAttempt = new AuthenticationAttempt
        {
            TenantIdentityProviderId = tenantIdentityProvider.Id,
            Scheme = tenantIdentityProvider.Scheme,
            CreatedAt = timeNow,
            ExpiresAt = timeNow.AddMinutes(5),
            Status = AuthenticationStatus.Pending,
            ProviderConfiguration = tenantIdentityProvider.Configuration
        };

        dbContext.Set<AuthenticationAttempt>().Add(authAttempt);

        await dbContext.SaveChangesAsync(cancellationToken);
        
        return new ExternalLoginResult(authAttempt.Id, tenantIdentityProvider.Scheme, returnPath);
    }
}