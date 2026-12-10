using System.Security.Claims;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Authentication.ProviderValidators;

public class MicrosoftProviderValidator: IProviderValidator
{
    public IdentityProviderType ProviderType => IdentityProviderType.Microsoft;
    
    public bool Validate(ClaimsPrincipal principal, TenantProviderConfiguration configuration) {
        if (configuration is not TenantProviderConfiguration.Microsoft microsoft)
            return false;
        
        var hostedTenantId = principal.FindFirst("tid")?.Value;

        if (string.IsNullOrWhiteSpace(hostedTenantId))
            return false;

        return Guid.TryParse(hostedTenantId, out var actualTenantId)
               && actualTenantId == microsoft.TenantId;
    }
}