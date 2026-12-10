using Nexus.Database.Entities.Identity;

namespace Nexus.Database.Entities;

public interface ITenantUser
{
    public Guid TenantUserId { get; set; }
    public TenantUser? TenantUser { get; set; }
}