using Nexus.Database.Enums;

namespace Nexus.Database.Entities.Identity;

public sealed class User: IEntity
{
    public required Guid Id { get; set; }
    public required string DisplayName { get; set; }
    public string? Email { get; set; }
    public required UserStatus Status { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public ICollection<ExternalIdentity> ExternalIdentities = [];
    public ICollection<TenantUser> Tenants = [];
}