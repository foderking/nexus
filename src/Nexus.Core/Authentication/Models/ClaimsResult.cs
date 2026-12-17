namespace Nexus.Core.Authentication.Models;

public record ClaimsResult(
    string Subject,
    string? Email,
    string Name
);