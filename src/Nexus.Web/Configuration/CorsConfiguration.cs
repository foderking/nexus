namespace Nexus.Web.Configuration;

public static class CorsConfiguration
{
    public static void ConfigureCorsServices(this IServiceCollection services, IConfiguration configuration) {
        string[] allowedOrigins = configuration.GetSection("AllowedOrigins").Get<string[]>()
            ?? throw new InvalidOperationException("CORS origins configuration is missing.");

        services.AddCors(opt =>
        {
            opt.AddPolicy("DefaultPolicy", pol =>
            {
                pol.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowCredentials()
                    .AllowAnyMethod();
            });
        });
    }

    public static void ConfigureCorsApplication(this WebApplication app, IConfiguration configuration) {
        app.UseCors("DefaultPolicy");
    }
}