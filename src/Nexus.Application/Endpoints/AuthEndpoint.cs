using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Nexus.Application.Features.Auth;
using Nexus.Core.Models;

namespace Nexus.Application.Endpoints;

public static class AuthEndpoint
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder application) {
        var app = application.MapGroup("").WithTags("Auth");
        
        app.MapEndpoint<Login.Request, NoResult>(HttpMethod.Post, "/auth/login");
        
        return application;
    }
}