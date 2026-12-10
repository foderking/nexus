using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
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
        
        if (context.Properties?.Items.TryGetValue(ApplicationAuthProperties.ATTEMPT, out var value) != true ||
            !Guid.TryParse(value, out var attemptId)) {
            context.Fail("Auth property missing.");
            return;
        }

        if (context.Properties?.Items.TryGetValue(ApplicationAuthProperties.ISSUER, out var issuer) != true 
            || string.IsNullOrWhiteSpace(issuer)) {
            context.Fail("Auth property missing.");
            return;
        }
        
        if (context.Principal is null) {
            context.Fail("Claims missing.");
            return;
        }

        var subject = context.Principal.FindFirst("sub")?.Value;
        
        if (subject is null) {
            context.Fail("Claims missing.");
            return;
        }
        
        var orchestrationResult = await orchestrationService.OrchestrateAsync(
           new LoginOrchestrationModel(
               AttemptId: attemptId,
               Principal: context.Principal,
               Scheme: context.Scheme.Name,
               Subject: subject,
               context.Principal.FindFirst(ClaimTypes.Email)?.Value,
               context.Principal.FindFirst(ClaimTypes.GivenName)?.Value,
               LastName: context.Principal.FindFirst(ClaimTypes.Surname)?.Value,
               Issuer: issuer
           ),
           context.HttpContext.RequestAborted
        );

        if (orchestrationResult is not
            NexusResult<LoginOrchestrationResult, LoginOrchestrationError>.Success(var res)) {
            context.Fail("Login failed.");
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
        
        context.Principal = new ClaimsPrincipal(appIdentity);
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