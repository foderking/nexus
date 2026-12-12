using Nexus.Database.Enums;

namespace Nexus.Core.Authentication.Models;

public record IdentityQueryResult(
    Guid ExternalId,
    Guid? UserId,
    UserStatus? UserStatus,
    Guid? TenantUserId,
    TenantUserStatus? TenantUserStatus
);