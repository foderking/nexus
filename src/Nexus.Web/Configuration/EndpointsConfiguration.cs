using Nexus.Application.Endpoints;
using Nexus.Application.Features.Auth;
using Nexus.Core.Models;

namespace Nexus.Web.Configuration;

public static class EndpointsConfiguration
{

    public static void ConfigureEndpointsApplication(this WebApplication app, IConfiguration configuration) {
        app.MapGroup("/api")
            .MapAuthEndpoints();
    }

    public static void ConfigureEndpointsServices(this IServiceCollection services, IConfiguration configuration) {
    }
}