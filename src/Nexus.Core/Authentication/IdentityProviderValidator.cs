using System.Security.Claims;
using Nexus.Core.Authentication.Abstractions;
using Nexus.Core.Authentication.ProviderValidators;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Authentication;

public class IdentityProviderValidator(IEnumerable<IProviderValidator> validators): IIdentityProviderValidator
{
    readonly Dictionary<IdentityProviderType, IProviderValidator> providerValidatorDict =
        validators.ToDictionary(x => x.ProviderType);

    public bool Validate(IdentityProviderType provType, ClaimsPrincipal principal, TenantProviderConfiguration config) {
        if (!providerValidatorDict.TryGetValue(provType, out var providerValidator))
            return false;

        return providerValidator.Validate(principal, config);
    }
}