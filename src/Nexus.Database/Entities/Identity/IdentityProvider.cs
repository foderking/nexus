using Nexus.Database.Enums;

namespace Nexus.Database.Entities.Identity;

public class IdentityProvider: IEntity
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required IdentityProviderType ProviderType { get; set; }
    public required string Scheme { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
}