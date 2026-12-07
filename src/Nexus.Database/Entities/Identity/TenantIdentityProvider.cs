namespace Nexus.Database.Entities.Identity;

public class TenantIdentityProvider: IEntity, ITenant
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    public Guid IdentityProviderId { get; set; }
    public IdentityProvider? IdentityProvider { get; set; }
    public required bool Enabled { get; set; }
    public required string Authority { get; set; }
    public required string Issuer { get; set; }
    public required string ClientId { get; set; }
    public required string Domain { get; set; }
}