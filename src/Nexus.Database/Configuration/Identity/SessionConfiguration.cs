using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Database.Entities;
using Nexus.Database.Entities.Identity;

namespace Nexus.Database.Configuration.Identity;

public class SessionConfiguration: IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder) {
        builder.ToTable("session", DatabaseSchema.Identity);

        builder
            .HasIndex(x => new {x.TenantUserId, x.Status})
            .HasFilter("status = 'active'")
            .IsUnique();
    }
}