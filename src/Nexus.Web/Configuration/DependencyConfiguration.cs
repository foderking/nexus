using Nexus.Core.Authentication;
using Nexus.Core.Authentication.Abstractions;
using Nexus.Core.Authentication.EventManagers;
using Nexus.Core.Authentication.ProviderValidators;

namespace Nexus.Web.Configuration;

public static class DependencyConfiguration
{
    public static void ConfigureDependencyServices(this IServiceCollection services, IConfiguration configuration) {
        services.AddHttpContextAccessor();
        services.AddScoped<ExternalLoginService>();
        services.AddScoped<IIdentityProviderValidator, IdentityProviderValidator>();
        services.AddScoped<IdentityResolutionService>();
        services.AddScoped<AccountProvisioningService>();
        services.AddScoped<ApplicationSessionService>();
        services.AddScoped<LoginOrchestrationService>();
        services.AddSingleton<IClaimExtractor, ClaimExtractor>();
        services.AddScoped<IProviderValidator, GoogleProviderValidator>();
        services.AddScoped<IProviderValidator, MicrosoftProviderValidator>();
        services.AddTransient<ExternalLoginEventManager>();
        services.AddTransient<SessionEventManager>();
    }
}