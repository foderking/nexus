namespace Nexus.Core.Services.Models;

public record ExternalLoginModel(string TenantSlug, Guid IdentityProviderId, string? ReturnPath);