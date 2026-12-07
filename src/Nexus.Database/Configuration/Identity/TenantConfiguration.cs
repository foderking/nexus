using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Database.Entities;
using Nexus.Database.Entities.Identity;

namespace Nexus.Database.Configuration.Identity;

public class TenantConfiguration: IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder) {
        builder.ToTable("tenant", DatabaseSchema.Identity);
        builder
            .HasIndex(x => x.Slug)
            .IsUnique();
    }
}