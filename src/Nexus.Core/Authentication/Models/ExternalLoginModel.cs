using Nexus.Database.Enums;

namespace Nexus.Core.Authentication.Models;

public record ExternalLoginModel(
    string TenantSlug, 
    IdentityProviderType ProviderType, 
    string? ReturnPath,
    string? IpAddress
);