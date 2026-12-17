namespace Nexus.Web.Configuration;

public static class RateLimitingConfiguration
{

    public static void ConfigureRateLimitServices(this IServiceCollection services, IConfiguration configuration) {
        
    }
    public static void ConfigureRateLimitApplication(this WebApplication app, IConfiguration configuration) { }
}