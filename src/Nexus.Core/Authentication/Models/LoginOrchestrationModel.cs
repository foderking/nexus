using System.Security.Claims;

namespace Nexus.Core.Authentication.Models;

public record LoginOrchestrationModel(
    Guid AttemptId,
    ClaimsPrincipal Principal,
    string Scheme,
    string Subject,
    string? Email,
    string? FirstName,
    string? LastName,
    string Issuer
);