using Nexus.Database.Enums;

namespace Nexus.Database.Entities.Identity;

public class Session: IEntity, ITenantUser
{
    public Guid Id { get; set; }
    public required Guid TenantUserId { get; set; }
    public TenantUser? TenantUser { get; set; }
    public required SessionStatus Status { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public required DateTimeOffset ExpiresAt { get; set; }
    public required DateTimeOffset LastActivityAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public Guid AuthenticationAttemptId { get; set; }
    public AuthenticationAttempt? AuthenticationAttempt { get; set; }
}