using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Database.Entities;
using Nexus.Database.Entities.Identity;

namespace Nexus.Database.Configuration.Identity;

public class IdentityProviderConfiguration: IEntityTypeConfiguration<IdentityProvider>
{
    public void Configure(EntityTypeBuilder<IdentityProvider> builder) {
        builder.ToTable("identity_provider", DatabaseSchema.Identity);
        builder
            .HasIndex(x => x.ProviderType)
            .IsUnique();
    }
}