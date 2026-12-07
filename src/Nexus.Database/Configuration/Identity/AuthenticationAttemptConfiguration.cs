using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Database.Entities;
using Nexus.Database.Entities.Identity;

namespace Nexus.Database.Configuration.Identity;

public class AuthenticationAttemptConfiguration: IEntityTypeConfiguration<AuthenticationAttempt>
{
    public void Configure(EntityTypeBuilder<AuthenticationAttempt> builder) {
        builder.ToTable("authentication_attempt", DatabaseSchema.Identity);
    }
}