using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Validators;
using Nexus.Identity;
using Nexus.Identity.Events;
using Nexus.Web.Settings;

namespace Nexus.Web.Configuration;

public static class AuthenticationConfiguration
{
    private const string COOKIE_SCHEME = "ApplicationCookie";
    private const string OIDC_SCHEME = "ExternalOIDC";
    
    public static void ConfigureAuthenticationServices(this IServiceCollection services, IConfiguration configuration) {
        var cookieSettings = configuration.GetSection(CookieSettings.NAME).Get<CookieSettings>()
            ?? throw new InvalidOperationException("Cookie configuration is missing.");
        var microsoftSettings = configuration.GetSection(MicrosoftAuthSettings.NAME).Get<MicrosoftAuthSettings>()
            ?? throw new InvalidOperationException("Entra ID configuration is missing.");
        var googleSettings = configuration.GetSection(GoogleAuthSettings.NAME).Get<GoogleAuthSettings>()
            ?? throw new InvalidOperationException("Google workspace configuration is missing.");
        
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = COOKIE_SCHEME;
            options.DefaultChallengeScheme = OIDC_SCHEME;
        })
        .AddCookie(COOKIE_SCHEME, options =>
        {
            options.Cookie.Name = "__Host-Nexus";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;

            options.ExpireTimeSpan = TimeSpan.FromHours(cookieSettings.ExpiryInHours);
            options.SlidingExpiration = true;

            options.Events.OnRedirectToLogin = context => {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            };
        })
        .AddOpenIdConnect(AuthenticationSchemes.Google, OpenIdConfigurator.Configure(
            new OpenIdConfigurator.Options<GoogleEvents>
            {
                ClientId = googleSettings.ClientId,
                ClientSecret = googleSettings.ClientSecret,
                Authority = googleSettings.Authority,
                Callback = "/signin-google"
            })
        )
        .AddOpenIdConnect(AuthenticationSchemes.Microsoft, OpenIdConfigurator.Configure(
            new OpenIdConfigurator.Options<MicrosoftEvents>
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
    }
    
}