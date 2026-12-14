namespace Nexus.Core.Authentication.Models;

public record AuthenticationResult (
    string Issuer,
    string Subject,
    string? Email,
    string Name,
    Guid TenantId,
    Guid AttemptId
);