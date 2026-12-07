namespace Nexus.Database.Entities.Identity;

public sealed class ExternalIdentity: IEntity
{
    public required Guid Id { get; set; }
    public required string Issuer { get; set; }
    public required string Subject { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public Guid IdentityProviderId { get; set; }
    public IdentityProvider? IdentityProvider { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
}