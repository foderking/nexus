using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Database.Entities;
using Nexus.Database.Entities.Identity;

namespace Nexus.Database.Configuration.Identity;

public class ExternalIdentityConfiguration: IEntityTypeConfiguration<ExternalIdentity>
{
    public void Configure(EntityTypeBuilder<ExternalIdentity> builder) {
        builder.ToTable("external_identity", DatabaseSchema.Identity);
        builder
            .HasIndex(x => new { x.Issuer, x.Subject })
            .IsUnique();
    }
}