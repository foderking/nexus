using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Nexus.Core.Authentication.Models;

namespace Nexus.Core.Authentication.EventManagers;

public class SessionEventManager(ILogger<SessionEventManager> logger): CookieAuthenticationEvents
{

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context) {
        
        var rawSessionId = context.Principal?.FindFirst(ApplicationClaims.Session)?.Value;

        if (!Guid.TryParse(rawSessionId, out var sessionId)) {
            logger.LogInformation("Failed to extract session claim");
            context.RejectPrincipal();
            return;
        }
        
        var endpoint = context.HttpContext.GetEndpoint();

        // Skip session lookup on anonymous endpoints (reading context.User in anonyous endpoint might read revoked session)
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            return;

        var sessionService = context.HttpContext
            .RequestServices
            .GetRequiredService<ApplicationSessionService>();

        var valid = await sessionService.ValidateSessionAsync(
            sessionId, context.HttpContext.RequestAborted
        );

        if (!valid) {
            logger.LogInformation("Session state is invalid");
            await context.HttpContext.SignOutAsync(AuthenticationSchemes.Cookies);
            context.RejectPrincipal();
            return;
        }
    }
    
    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context){
        context.Response.StatusCode = 401;
        return Task.CompletedTask;
    }
}
