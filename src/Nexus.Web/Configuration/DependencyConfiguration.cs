using Nexus.Core.Services;
using Nexus.Identity.Events;

namespace Nexus.Web.Configuration;

public static class DependencyConfiguration
{
    public static void ConfigureDependencyServices(this IServiceCollection services, IConfiguration configuration) {
        services.AddHttpContextAccessor();
        services.AddTransient<GoogleEvents>();
        services.AddTransient<MicrosoftEvents>();
        services.AddScoped<ExternalLoginService>();
    }
}