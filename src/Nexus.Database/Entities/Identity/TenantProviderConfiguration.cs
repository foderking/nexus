using System.Text.Json.Serialization;

namespace Nexus.Database.Entities.Identity;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Google), "google")]
[JsonDerivedType(typeof(Microsoft), "microsoft")]
[JsonDerivedType(typeof(Custom), "custom")]
public abstract record TenantProviderConfiguration
{
    private TenantProviderConfiguration(){}

    public sealed record Google(IReadOnlyList<string> AllowedDomains) : TenantProviderConfiguration;
    public sealed record Microsoft(Guid TenantId) : TenantProviderConfiguration;
    public sealed record Custom() : TenantProviderConfiguration;
};