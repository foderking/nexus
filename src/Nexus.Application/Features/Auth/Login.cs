using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Nexus.Core.Models;
using Nexus.Core.Services;
using Nexus.Database;
using Nexus.Database.Enums;

namespace Nexus.Application.Features.Auth;

public class Login(ExternalLoginService loginService, IHttpContextAccessor contextAccessor, NexusDbContext dbContext)
    : INexusController<Login.Request, int>
{
    public record Request(string TenantSlug, IdentityProviderType ProviderType, string? ReturnPath);

    public async Task<NexusResult<ApiResult<int>, ApiError>> Handle(Request request, CancellationToken cancellationToken) {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var loginResult = await loginService.InitiateLogin(
            new(request.TenantSlug, request.ProviderType, request.ReturnPath),
            cancellationToken
        );
        await transaction.CommitAsync(cancellationToken);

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
        
        return new ApiResult<int>.NoContent();
    }
}