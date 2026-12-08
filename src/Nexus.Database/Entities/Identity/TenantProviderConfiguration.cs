using System.Text.Json.Serialization;

namespace Nexus.Database.Entities.Identity;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Google), "google")]
[JsonDerivedType(typeof(Microsoft), "microsoft")]
[JsonDerivedType(typeof(Custom), "custom")]
public abstract record TenantProviderConfiguration
{
    private TenantProviderConfiguration(){}

    public record Google(IReadOnlyList<string> Domains) : TenantProviderConfiguration;
    public record Microsoft(Guid TenantId) : TenantProviderConfiguration;
    public record Custom() : TenantProviderConfiguration;
};