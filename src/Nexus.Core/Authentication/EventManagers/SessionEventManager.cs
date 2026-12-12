using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;
using Nexus.Core.Authentication.Models;

namespace Nexus.Core.Authentication.EventManagers;

public class SessionEventManager: CookieAuthenticationEvents
{

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context) {
        
        var rawSessionId = context.Principal?.FindFirst(ApplicationClaims.Session)?.Value;

        if (!Guid.TryParse(rawSessionId, out var sessionId))
        {
            context.RejectPrincipal();
            return;
        }

        /*var sessionService = context.HttpContext
            .RequestServices
            .GetRequiredService<ApplicationSessionService>();

        var valid = await sessionService.ValidateSessionAsync(
            sessionId, context.HttpContext.RequestAborted
        );

        if (!valid)
        {
            context.RejectPrincipal();
        }*/
    }
    
    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context){
        context.Response.StatusCode = 401;
        return Task.CompletedTask;
    }
}
