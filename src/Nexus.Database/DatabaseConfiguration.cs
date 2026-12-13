using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nexus.Database.Enums;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace Nexus.Database;

public static class DatabaseConfiguration
{
    public static void ConfigureDatabase(this IServiceCollection services, string connectionString) {
        services.AddDbContext<NexusDbContext>(options =>
            options
                .UseNpgsql(connectionString, ConfigureEnums)
                .UseSnakeCaseNamingConvention()
        );
    }

    public static void ConfigureEnums(NpgsqlDbContextOptionsBuilder options) {
        options.MapEnum<TenantStatus>();
        options.MapEnum<UserStatus>();
        options.MapEnum<TenantUserStatus>();
        options.MapEnum<IdentityProviderType>();
        options.MapEnum<AuthenticationStatus>();
        options.MapEnum<SessionStatus>();
        options.ConfigureDataSource(dataSource => dataSource
            .EnableDynamicJson()
            .ConfigureJsonOptions(new JsonSerializerOptions
            {
                // This allows System.Text.Json to find $type anywhere in the jsonb payload
                AllowOutOfOrderMetadataProperties = true
            }));
    }
}