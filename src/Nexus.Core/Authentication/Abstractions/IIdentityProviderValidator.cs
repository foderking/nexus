using System.Security.Claims;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Authentication.Abstractions;

public interface IIdentityProviderValidator
{
    public bool Validate(IdentityProviderType provType, ClaimsPrincipal principal, TenantProviderConfiguration config);
}