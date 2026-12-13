
namespace Nexus.Web.Configuration;

public static class FrontendConfiguration
{
    public static void ConfigureFrontendServices(this IServiceCollection services, IConfiguration configuration) {
        services.AddRazorPages().AddApplicationPart(typeof(Nexus.UI.Pages.Boobs).Assembly);
    }

    public static void ConfigureFrontendApplication(this WebApplication app, IConfiguration configuration) {
        app.MapRazorPages();
    }
}