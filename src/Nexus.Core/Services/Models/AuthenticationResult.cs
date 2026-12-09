namespace Nexus.Core.Services.Models;

public record AuthenticationResult (
    string Issuer,
    string Subject,
    string? Email,
    string? DisplayName,
    bool EmailVerified,
    Guid TenantId,
    Guid AttemptId
);