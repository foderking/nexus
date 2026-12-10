using System.Security.Claims;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Authentication.ProviderValidators;

public class GoogleProviderValidator: IProviderValidator
{
    public IdentityProviderType ProviderType => IdentityProviderType.Google;
    
    public bool Validate(ClaimsPrincipal principal, TenantProviderConfiguration configuration) {
        if (configuration is not TenantProviderConfiguration.Google google)
            return false;

        var hostedDomain = principal.FindFirst("hd")?.Value;

        if (string.IsNullOrWhiteSpace(hostedDomain))
            return false;

        return google.AllowedDomains.Any(domain =>
            string.Equals(
                domain,
                hostedDomain,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }
}