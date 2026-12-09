using Nexus.Core.Services;
using Nexus.Identity.ProviderValidators;

namespace Nexus.Web.Configuration;

public static class DependencyConfiguration
{
    public static void ConfigureDependencyServices(this IServiceCollection services, IConfiguration configuration) {
        services.AddHttpContextAccessor();
        services.AddScoped<ExternalLoginService>();
        services.AddScoped<IdentityProviderValidator>();
        services.AddScoped<IdentityResolutionService>();
        services.AddScoped<IProviderValidator, GoogleProviderValidator>();
        services.AddScoped<IProviderValidator, MicrosoftProviderValidator>();
    }
}