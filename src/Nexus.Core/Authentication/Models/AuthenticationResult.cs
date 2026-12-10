namespace Nexus.Core.Authentication.Models;

public record AuthenticationResult (
    string Issuer,
    string Subject,
    string? Email,
    string? FirstName,
    string? LastName,
    Guid TenantId,
    Guid AttemptId
);