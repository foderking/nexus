using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Nexus.Core.Services;
using Nexus.Database.Enums;

namespace Nexus.Application.Features.Auth;

public class Login
{
    public record Request(string TenantSlug, IdentityProviderType ProviderType, string? ReturnPath);

    public static async Task<Results<ChallengeHttpResult, Conflict<ProblemDetails>>> Handle(Request request, ExternalLoginService loginService, CancellationToken cancellationToken) {
        var loginResult = await loginService.InitiateLogin(
            new(request.TenantSlug, request.ProviderType, request.ReturnPath),
            cancellationToken
        );

        if (loginResult.IsFailure)
            return TypedResults.Conflict(new ProblemDetails { Detail = "Invalid login details." });
        
        var loginResultValue = loginResult.Value;
        
        var properties = new AuthenticationProperties
        {
            RedirectUri = loginResultValue.ReturnPath,
            Items = { ["attempt_id"] = loginResultValue.Id.ToString() }
        };

        return TypedResults.Challenge(properties, [loginResultValue.Scheme]);
    }
}