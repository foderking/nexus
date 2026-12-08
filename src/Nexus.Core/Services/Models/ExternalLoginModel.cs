using Nexus.Database.Enums;

namespace Nexus.Core.Services.Models;

public record ExternalLoginModel(
    string TenantSlug, 
    IdentityProviderType ProviderType, 
    string? ReturnPath
);