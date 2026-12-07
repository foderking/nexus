namespace Nexus.Database.Entities.Identity;

public class AuthenticationAttempt: IEntity
{
    public Guid Id { get; set; }
    public Guid TenantIdentityProviderId { get; set; }
    public TenantIdentityProvider? TenantIdentityProvider { get; set; }
    public required string Issuer { get; set; }
    public required string ClientId { get; set; }
    public required string Domain { get; set; }
    public required string Scheme { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public required DateTimeOffset ExpiredAt { get; set; }
    public bool? IsSuccess { get; set; }
    public long? ResolvedUserId { get; set; }
    public User? ResolverUser { get; set; }
}