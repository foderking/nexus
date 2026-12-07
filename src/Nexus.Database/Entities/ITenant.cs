using Nexus.Database.Entities.Identity;

namespace Nexus.Database.Entities;

public interface ITenant
{
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
}