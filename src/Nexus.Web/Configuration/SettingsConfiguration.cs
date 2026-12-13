using Nexus.Core.Settings;

namespace Nexus.Web.Configuration;

public static class SettingsConfiguration
{

    public static void ConfigureSettingsServices(this IServiceCollection services, IConfiguration configuration) {
        services.AddOptions<CookieSettings>()
            .BindConfiguration(CookieSettings.NAME)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<GoogleAuthSettings>()
            .BindConfiguration(GoogleAuthSettings.NAME)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<MicrosoftAuthSettings>()
            .BindConfiguration(MicrosoftAuthSettings.NAME)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<ProxySettings>()
            .BindConfiguration(ProxySettings.NAME)
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }
}