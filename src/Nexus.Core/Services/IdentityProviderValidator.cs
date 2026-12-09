using System.Security.Claims;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;
using Nexus.Identity;
using Nexus.Identity.ProviderValidators;

namespace Nexus.Core.Services;

public class IdentityProviderValidator(IEnumerable<IProviderValidator> validators)
{
    readonly Dictionary<IdentityProviderType, IProviderValidator> providerValidatorDict =
        validators.ToDictionary(x => x.ProviderType);

    public bool Validate(string scheme, ClaimsPrincipal principal, TenantProviderConfiguration config) {
        IdentityProviderType? provType = scheme switch
        {
            AuthenticationSchemes.Google => IdentityProviderType.Google,
            AuthenticationSchemes.Microsoft => IdentityProviderType.Microsoft,
            _ => null
        };
        
        if (provType is null) return false;

        if (!providerValidatorDict.TryGetValue(provType.Value, out var providerValidator))
            return false;

        return providerValidator.Validate(principal, config);
    }
}