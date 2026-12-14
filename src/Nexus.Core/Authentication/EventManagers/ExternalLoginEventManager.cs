using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;

namespace Nexus.Core.Authentication.EventManagers;

public class ExternalLoginEventManager(ILogger<ExternalLoginEventManager> logger): OpenIdConnectEvents
{
    
    public override async Task TicketReceived(TicketReceivedContext context) {
        var orchestrationService = context.HttpContext
            .RequestServices
            .GetRequiredService<LoginOrchestrationService>();
        
        var orchestrationResult = await orchestrationService.OrchestrateAsync(
           new LoginOrchestrationModel(
               Properties: context.Properties,
               Principal: context.Principal,
               Scheme: context.Scheme.Name
           ),
           context.HttpContext.RequestAborted
        );

        if (orchestrationResult is not Success<LoginOrchestrationResult>(var res)) {
        
            logger.LogInformation("External login failed with error of {0}", orchestrationResult.Error);
            context.HandleResponse(); // Stop default redirects or system behavior [1]
    
            var response = context.HttpContext.Response;
            response.StatusCode = StatusCodes.Status401Unauthorized;
            response.ContentType = "application/json";

            // Extract the exact error string you supplied in context.Fail()
            await response.WriteAsJsonAsync(new
            {
                Type = "https://ietf.org",
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "Authentication failed."
            });
            return;
        }

        var appIdentity = new ClaimsIdentity(
            authenticationType: AuthenticationSchemes.Cookies,
            claims: [
                new Claim(ApplicationClaims.User, res.UserId.ToString()),
                new Claim(ApplicationClaims.Session, res.SessionId.ToString()),
                new Claim(ApplicationClaims.Tenant, res.TenantId.ToString()),
                new Claim(ApplicationClaims.TenantUser, res.TenantUserId.ToString())
            ]
        );
        
        context.Principal= new ClaimsPrincipal(appIdentity);
        context.Properties = new AuthenticationProperties
        {
            IsPersistent = true,   // writes Expires = now + ExpiryInHours
            AllowRefresh = true,   // sliding renewal re-issues the cookie with a new Expires
        };

    }
    
    public override Task TokenValidated(TokenValidatedContext context) {
        var issuer = context.SecurityToken.Issuer;

        if (string.IsNullOrWhiteSpace(issuer))
        {
            context.Fail("Invalid token issuer.");
            return Task.CompletedTask;
        }

        context.Properties?.Items[ApplicationAuthProperties.ISSUER] = issuer;

        return Task.CompletedTask;
    }
}