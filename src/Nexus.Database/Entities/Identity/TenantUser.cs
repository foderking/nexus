using Nexus.Database.Enums;

namespace Nexus.Database.Entities.Identity;

public sealed class TenantUser: IEntity
{
    public required Guid Id { get; set; }
    public required TenantUserStatus Status { get; set; }
    public required DateTimeOffset JoinedAt { get; set; }
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }

}