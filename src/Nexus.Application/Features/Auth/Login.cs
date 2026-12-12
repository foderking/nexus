using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Nexus.Core.Authentication;
using Nexus.Core.Authentication.Models;
using Nexus.Database.Enums;

namespace Nexus.Application.Features.Auth;

public class Login
{
    public record Request(string TenantSlug, IdentityProviderType ProviderType, string? ReturnPath);

    public static async Task<Results<ChallengeHttpResult, NotFound<ProblemDetails>>> Handle([AsParameters]Request request, ExternalLoginService loginService, IHttpContextAccessor contextAccessor, CancellationToken cancellationToken) {
        var loginResult = await loginService.InitiateLoginAsync(
            new (
                TenantSlug: request.TenantSlug,
                ProviderType: request.ProviderType,
                ReturnPath: request.ReturnPath,
                IpAddress: contextAccessor
                    .HttpContext?
                    .Connection
                    .RemoteIpAddress?
                    .ToString()
            ),
            cancellationToken
        );

        if (loginResult.IsFailure)
            return TypedResults.NotFound(new ProblemDetails { Detail = "Provider not found." });
        
        var loginResultValue = loginResult.Val;
        
        var properties = new AuthenticationProperties
        {
            //RedirectUri = loginResultValue.ReturnPath,
            Items = { [ApplicationAuthProperties.ATTEMPT] = loginResultValue.Id.ToString() }
        };

        return TypedResults.Challenge(properties, [loginResultValue.Scheme]);
    }
}