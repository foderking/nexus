using Nexus.Web.Configuration;

namespace Nexus.Web;

public static class Program
{
    public static void Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.ConfigureServices(builder.Configuration);
        var app = builder.Build();
        app.ConfigurePipelines(builder.Configuration);
        app.Run();
    }

    public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration) {
        services.ConfigureProxyServices(configuration);
        //services.AddProblemDetails();
        //services.AddExceptionHandler<GlobalExceptionHandler>();
        services.ConfigureSettingsServices(configuration);
        //services.ConfigureHttpClientServices(configuration);
        services.ConfigureDependencyServices(configuration);
        services.ConfigureDatabaseServices(configuration);
        services.ConfigureAuthenticationServices(configuration);
        //services.ConfigureAuthorizationServices(configuration);
        //services.ConfigureRateLimitServices(configuration);
        services.ConfigureCorsServices(configuration);
        //services.ConfigureOpenTelemetryServices(configuration);
        //services.ConfigureMassTransitServices(configuration);
        services.AddAntiforgery();
        services.ConfigureScalarServices(configuration);
        //services.ConfigureHangfireServices(configuration);
        services.ConfigureJsonServices(configuration);
        services.ConfigureEndpointsServices(configuration);
        services.ConfigureFrontendServices(configuration);
    }

    public static void ConfigurePipelines(this WebApplication app, IConfiguration configuration) {
        app.ConfigureProxyApplication(configuration);
        //app.UseExceptionHandler();
        if (app.Environment.IsProduction()) {
            app.UseHsts();
            app.UseHttpsRedirection();
        }
        //else {
        //    app.ConfigureLoggingApplication(configuration);
        //}
        //app.UseRouting();
        app.UseStaticFiles(); 
        app.ConfigureCorsApplication(configuration);
        app.ConfigureAuthenticationApplication(configuration);
        //app.ConfigureRateLimitApplication(configuration);
        //app.ConfigureAuthorizationApplication(configuration);
        app.UseAntiforgery();
        //app.ConfigureOpenTelemetryApplication(configuration);
        app.ConfigureScalarApplication(configuration);
        //app.ConfigureHangfireApplication(configuration);
        app.ConfigureEndpointsApplication(configuration);
        app.ConfigureFrontendApplication(configuration);
    }
}