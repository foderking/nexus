using Microsoft.IdentityModel.Validators;
using Nexus.Core.Authentication;
using Nexus.Core.Authentication.EventManagers;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Settings;

namespace Nexus.Web.Configuration;

public static class AuthenticationConfiguration
{
    public static void ConfigureAuthenticationServices(this IServiceCollection services, IConfiguration configuration) {
        var cookieSettings = configuration.GetSection(CookieSettings.NAME).Get<CookieSettings>()
            ?? throw new InvalidOperationException("Cookie configuration is missing.");
        var microsoftSettings = configuration.GetSection(MicrosoftAuthSettings.NAME).Get<MicrosoftAuthSettings>()
            ?? throw new InvalidOperationException("Entra ID configuration is missing.");
        var googleSettings = configuration.GetSection(GoogleAuthSettings.NAME).Get<GoogleAuthSettings>()
            ?? throw new InvalidOperationException("Google workspace configuration is missing.");
        
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = AuthenticationSchemes.Cookies;
        })
        .AddCookie(AuthenticationSchemes.Cookies, options =>
        {
            options.Cookie.Name = "__Host-Nexus";
            options.Cookie.Path = "/";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;

            options.ExpireTimeSpan = TimeSpan.FromHours(cookieSettings.ExpiryInHours);
            options.SlidingExpiration = true;

            options.EventsType = typeof(SessionEventManager);

            options.LoginPath = "/login";
            options.AccessDeniedPath = "/error/403";
        })
        .AddOpenIdConnect(AuthenticationSchemes.Google, OpenIdConfigurator.Configure(
            new OpenIdConfigurator.Options
            {
                ClientId = googleSettings.ClientId,
                ClientSecret = googleSettings.ClientSecret,
                Authority = googleSettings.Authority,
                Callback = "/signin-google"
            })
        )
        .AddOpenIdConnect(AuthenticationSchemes.Microsoft, OpenIdConfigurator.Configure(
            new OpenIdConfigurator.Options
            {
                ClientId = microsoftSettings.ClientId,
                ClientSecret = microsoftSettings.ClientSecret,
                Authority = microsoftSettings.Authority,
                Callback = "/signin-microsoft",
                IssuerValidator = AadIssuerValidator
                    .GetAadIssuerValidator(microsoftSettings.Authority)
                    .Validate
            })
        );
    }
    public static void ConfigureAuthenticationApplication(this WebApplication app, IConfiguration configuration) {
        app.UseAuthentication();
    }
    
}