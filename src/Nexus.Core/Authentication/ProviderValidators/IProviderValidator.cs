using System.Security.Claims;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Authentication.ProviderValidators;

public interface IProviderValidator
{
    IdentityProviderType ProviderType { get; }

    bool Validate(ClaimsPrincipal principal, TenantProviderConfiguration configuration);
}