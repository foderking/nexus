using Scalar.AspNetCore;

namespace Nexus.Web.Configuration;

public static class ScalarConfiguration
{
    public static void ConfigureScalarServices(this IServiceCollection services, IConfiguration configuration) {
        if (services.BuildServiceProvider().GetRequiredService<IWebHostEnvironment>().IsProduction()) return;
        
        services.AddOpenApi();
    }
    public static void ConfigureScalarApplication(this WebApplication app, IConfiguration configuration) {
        if (app.Environment.IsProduction()) return;
        
        app.MapOpenApi()
            .AllowAnonymous();
        app.MapScalarApiReference()
            .AllowAnonymous();
    }
}