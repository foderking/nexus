using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Nexus.Application.Features.Auth;
using Nexus.Core.Authentication.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;

namespace Nexus.Application.Endpoints;

public static class AuthEndpoint
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder application) {
        var app = application.MapGroup("").WithTags("Auth");

        app.MapGet("/auth/login", Login.Handle).AllowAnonymous();
        app.MapPost("/auth/google", new Func<List<TenantProviderConfiguration>>(() =>
        {
            return [
                new TenantProviderConfiguration.Microsoft(new Guid("1857e124-8040-4599-b9f1-fe5c1c4ba502")),
                new TenantProviderConfiguration.Google(["example.com"])
            ];
        }) ).AllowAnonymous();
        app.MapGet("/auth/me", new Func<HttpContext, NexusDbContext, Task<Results<UnauthorizedHttpResult, Ok<User>>>>(async (HttpContext context, NexusDbContext dbContext) => {
            var userId = context.User.FindFirst(ApplicationClaims.User)?.Value;
            if (userId is null) return TypedResults.Unauthorized();

            return TypedResults.Ok(await dbContext.ReadOnly<User>().Where(x => x.Id == Guid.Parse(userId))
                .FirstOrDefaultAsync());
        }));
        
        return application;
    }
}