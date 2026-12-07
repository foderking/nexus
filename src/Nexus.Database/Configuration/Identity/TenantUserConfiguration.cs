using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Database.Entities;
using Nexus.Database.Entities.Identity;

namespace Nexus.Database.Configuration.Identity;

public class TenantUserConfiguration: IEntityTypeConfiguration<TenantUser>
{
    public void Configure(EntityTypeBuilder<TenantUser> builder) {
        builder.ToTable("tenant_user", DatabaseSchema.Identity);
        builder
            .HasIndex(x => new { x.TenantId, x.UserId })
            .IsUnique();
    }
}