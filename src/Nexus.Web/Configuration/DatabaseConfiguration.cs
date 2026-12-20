using Nexus.Database;

namespace Nexus.Web.Configuration;

public static class DatabaseConfiguration
{
    public static void ConfigureDatabaseServices(this IServiceCollection services, IConfiguration configuration) {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");

        if(string.IsNullOrWhiteSpace(connectionString)) 
            throw new InvalidOperationException("Connection string not found");
        
        //services.ConfigureDatabase(connectionString);
        services.AddDbContext<NexusDbContext>(DatabaseSetup.Configure(connectionString));
    }
}