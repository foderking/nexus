using System.ComponentModel.DataAnnotations.Schema;
using Nexus.Database.Enums;

namespace Nexus.Database.Entities.Identity;

public class AuthenticationAttempt: IEntity
{
    public const int EXPIRY_IN_MINUTES = 5;
    public Guid Id { get; set; }
    public Guid TenantIdentityProviderId { get; set; }
    public TenantIdentityProvider? TenantIdentityProvider { get; set; }
    public required AuthenticationStatus Status { get; set; }
    public required string Scheme { get; set; }
    [Column(TypeName="jsonb")]
    public TenantProviderConfiguration? ProviderConfiguration { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public required DateTimeOffset ExpiresAt { get; set; }
    public string? IpAddress { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    
    public Session? Session { get; set; }
}