using Nexus.Database.Enums;

namespace Nexus.Database.Entities.Identity;

public sealed class Tenant: IEntity
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public required TenantStatus Status { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public ICollection<TenantUser> Users = [];
}