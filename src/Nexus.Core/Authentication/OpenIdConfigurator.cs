using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Nexus.Core.Authentication.EventManagers;
using Nexus.Core.Authentication.Models;

namespace Nexus.Core.Authentication;

public static class OpenIdConfigurator
{
    public class Options
    {
        public required string Authority { get; set; }
        public required string ClientId { get; set; }
        public required string Callback { get; set; }
        public required string ClientSecret { get; set; }
        public IssuerValidator? IssuerValidator { get; set; }
    }
    
    public static Action<OpenIdConnectOptions> Configure(Options configuratorOptions) =>
        options =>
        {
            options.Authority = configuratorOptions.Authority;
            options.ClientId = configuratorOptions.ClientId;
            options.ClientSecret = configuratorOptions.ClientSecret;
            options.CallbackPath = configuratorOptions.Callback;
            
            options.ResponseType = "code";
            options.UsePkce = true;
            options.RequireHttpsMetadata = true;
            options.EventsType = typeof(ExternalLoginEventManager);
            
            options.GetClaimsFromUserInfoEndpoint = false;
            options.SaveTokens = false;
            options.MapInboundClaims = false;
            
            
            options.Scope.Clear();
            options.Scope.Add("openid");
            options.Scope.Add("profile");
            options.Scope.Add("email");
            
            options.SignInScheme = AuthenticationSchemes.Cookies;

            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,
                    NameClaimType = "name"
                };

            if (configuratorOptions.IssuerValidator is not null)
                options.TokenValidationParameters.IssuerValidator = configuratorOptions.IssuerValidator;
        };
}