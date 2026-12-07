namespace Nexus.Database.Entities;

public interface ITenantUser
{
    public Guid UserId { get; set; }
    public Guid TenantId { get; set; }
}