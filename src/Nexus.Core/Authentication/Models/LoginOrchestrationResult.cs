namespace Nexus.Core.Authentication.Models;

public record LoginOrchestrationResult(
    Guid UserId, Guid TenantUserId, Guid TenantId, Guid SessionId
);