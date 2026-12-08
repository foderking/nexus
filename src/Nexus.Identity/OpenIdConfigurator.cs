using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Nexus.Identity;

public static class OpenIdConfigurator
{
    public class Options<T> where T: OpenIdConnectEvents     
    {
        public required string Authority { get; set; }
        public required string ClientId { get; set; }
        public required string Callback { get; set; }
        public required string ClientSecret { get; set; }
        public IssuerValidator? IssuerValidator { get; set; }
    }
    
    public static Action<OpenIdConnectOptions> Configure<T>(Options<T> configuratorOptions) where T : OpenIdConnectEvents =>
        options =>
        {
            options.Authority = configuratorOptions.Authority;
            options.ClientId = configuratorOptions.ClientId;
            options.ClientSecret = configuratorOptions.ClientSecret;
            options.CallbackPath = configuratorOptions.Callback;
            
            options.ResponseType = "code";
            options.UsePkce = true;
            options.RequireHttpsMetadata = true;
            options.EventsType = typeof(T);
            
            options.GetClaimsFromUserInfoEndpoint = false;
            options.SaveTokens = false;
            options.MapInboundClaims = false;
            
            
            options.Scope.Clear();
            options.Scope.Add("openid");
            options.Scope.Add("profile");
            options.Scope.Add("email");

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

            //options.SignInScheme = COOKIE_SCHEME;

            if (configuratorOptions.IssuerValidator is not null)
                options.TokenValidationParameters.IssuerValidator = configuratorOptions.IssuerValidator;
        };
}