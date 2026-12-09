using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.DependencyInjection;

namespace Nexus.Identity;

public class ExternalLoginEventManager: OpenIdConnectEvents
{
    public override async Task TicketReceived(TicketReceivedContext context) {
        /*var loginService = context.HttpContext
            .RequestServices
            .GetRequiredService<ExternalLoginService>();
        
        
        if (context.Properties?.Items.TryGetValue("attempt_id", out var value) != true ||
            !Guid.TryParse(value, out var attemptId))
        {
            context.Fail("Authentication transaction is missing.");
            return;
        }

        if (context.Principal is null)
        {
            context.Fail("External identity is missing.");
            return;
        }


        var loginSuccess = await loginService.ValidateLoginAsync(
            attemptId, context.Principal, context.Scheme.Name, context.HttpContext.RequestAborted
        );

        if (!loginSuccess) {
            context.Fail("External authentication rejected.");
            return;
        }
        */
        //TODO identity resolution & provisioning
        //TODO sesssion creation
        //TODO create cookie & redirect
    }
}