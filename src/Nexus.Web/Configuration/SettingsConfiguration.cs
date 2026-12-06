using Nexus.Web.Settings;

namespace Nexus.Web.Configuration;

public static class SettingsConfiguration
{

    public static void ConfigureSettingsServices(this IServiceCollection services, IConfiguration configuration) {
        services.AddOptions<CookieSettings>()
            .BindConfiguration(CookieSettings.NAME)
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }
}