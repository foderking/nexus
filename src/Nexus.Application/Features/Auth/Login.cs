using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Nexus.Core.Models;
using Nexus.Core.Services;

namespace Nexus.Application.Features.Auth;

public class Login(ExternalLoginService loginService, IHttpContextAccessor contextAccessor): INexusController<Login.Request, NoResult>
{
    public record Request(string TenantSlug, Guid IdentityProviderId, string? ReturnPath);

    public async Task<NexusResult<NoResult, ApiError>> Handle(Request request, CancellationToken cancellationToken) {
        //var transaction = 
        var loginResult = await loginService.InitiateLogin(
            new(request.TenantSlug, request.IdentityProviderId, request.ReturnPath),
            cancellationToken
        );

        if (loginResult.IsFailure)
            return ApiError.Unprocessable(loginResult.Error.Message);
        
        var loginResultValue = loginResult.Value;
        
        var properties = new AuthenticationProperties
        {
            RedirectUri = loginResultValue.CallbackPath,
            Items =
            {
                ["ascendgate_transaction_id"] = loginResultValue.Id.ToString()
            }
        };

        if (contextAccessor.HttpContext is null)
            return ApiError.ServerError();

        await contextAccessor.HttpContext.ChallengeAsync(loginResultValue.Scheme, properties);
        return NoResult.Instance;
    }
}