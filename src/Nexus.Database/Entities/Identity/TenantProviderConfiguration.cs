using System.Text.Json.Serialization;

namespace Nexus.Database.Entities.Identity;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Google), "google")]
[JsonDerivedType(typeof(Microsoft), "microsoft")]
[JsonDerivedType(typeof(Custom), "custom")]
public abstract record TenantProviderConfiguration
{
    private TenantProviderConfiguration(){}

    public sealed record Google(IReadOnlyList<string> AllowedDomains) : TenantProviderConfiguration
    {
        public bool Equals(Google? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return AllowedDomains.SequenceEqual(other.AllowedDomains);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            foreach (var domain in AllowedDomains)
            {
                hash.Add(domain);
            }
            return hash.ToHashCode();
        }
    };
    public sealed record Microsoft(Guid TenantId) : TenantProviderConfiguration;
    public sealed record Custom() : TenantProviderConfiguration;
};