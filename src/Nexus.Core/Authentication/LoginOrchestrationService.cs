using System.Security.Claims;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;

namespace Nexus.Core.Authentication;

public class LoginOrchestrationService(
    ExternalLoginService loginService,
    IdentityResolutionService resolutionService,
    ApplicationSessionService sessionService,
    AccountProvisioningService provisioningService
)
{
    public async Task<NexusResult<LoginOrchestrationResult, LoginOrchestrationError>> OrchestrateAsync(
        LoginOrchestrationModel model, CancellationToken cancellationToken) {
        // validate tenant
        var tenantIdOption = await loginService.ValidateLoginAsync(
            model.AttemptId, model.Principal, model.Scheme, cancellationToken
        );

        if (tenantIdOption.IsNone)
            return LoginOrchestrationError.ExternalLoginValidationError.Instance;

        var authResult = new AuthenticationResult(
            Issuer: model.Issuer,
            Subject: model.Subject,
            Email: model.Email,
            FirstName: model.FirstName,
            LastName: model.LastName,
            TenantId: tenantIdOption.Value, 
            AttemptId: model.AttemptId
        );

        // resolve user
        var resolution = await resolutionService.ResolveAsync(
            authResult, cancellationToken
        );

        if (resolution is not IdentityResolutionResult.Resolved(var userId, var tenantUserId))
            return LoginOrchestrationError.IdentityResolutionError.Instance;
        
        // provision user
        await provisioningService.ProvisionAsync(cancellationToken);
        
        var session = await sessionService.CreateSessionAsync(
            tenantUserId, model.AttemptId, cancellationToken
        );
        
        if (session.IsNone)
            return LoginOrchestrationError.SessionCreationError.Instance;


        return new LoginOrchestrationResult(
            UserId: userId,
            SessionId: session.Value,
            TenantUserId: tenantUserId,
            TenantId: authResult.TenantId
        );
    }
}