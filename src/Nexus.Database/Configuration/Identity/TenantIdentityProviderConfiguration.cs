using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Database.Entities;
using Nexus.Database.Entities.Identity;

namespace Nexus.Database.Configuration.Identity;

public class TenantIdentityProviderConfiguration: IEntityTypeConfiguration<TenantIdentityProvider>
{
    public void Configure(EntityTypeBuilder<TenantIdentityProvider> builder) {
        builder.ToTable("tenant_identity_provider", DatabaseSchema.Identity);
        builder.HasIndex(x => new {x.TenantId, x.IdentityProviderId})
            .IsUnique();
    }
}