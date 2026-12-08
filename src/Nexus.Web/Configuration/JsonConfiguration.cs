namespace Nexus.Web.Configuration;

public static class JsonConfiguration
{
    public static void ConfigureJsonServices(this IServiceCollection services, IConfiguration configuration) {
        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.RespectNullableAnnotations = true;
        });
    }
}