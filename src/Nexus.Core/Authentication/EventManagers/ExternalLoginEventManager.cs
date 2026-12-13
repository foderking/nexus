using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;

namespace Nexus.Core.Authentication.EventManagers;

public class ExternalLoginEventManager: OpenIdConnectEvents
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
        
        await context.HttpContext.SignInAsync(
            AuthenticationSchemes.Cookies, 
            new ClaimsPrincipal(appIdentity), 
            new AuthenticationProperties
            {
                IsPersistent = context.Properties?.IsPersistent ?? false,
                ExpiresUtc = context.Properties?.ExpiresUtc,
                RedirectUri = context.Properties?.RedirectUri
            }
        );

        context.HandleResponse(); // Stop default redirects or system behavior [1]
        context.Response.Redirect("/api/auth/me");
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