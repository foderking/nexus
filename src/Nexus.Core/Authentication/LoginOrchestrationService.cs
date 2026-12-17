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
        // validate claims
        if (model.Properties?.Items.TryGetValue(ApplicationAuthProperties.ATTEMPT, out var value) != true ||
            !Guid.TryParse(value, out var attemptId))
            return new Failure<LoginOrchestrationError>(
                new LoginOrchestrationError.ValidationError("Attempt property not found")
            );

        if (model.Properties?.Items.TryGetValue(ApplicationAuthProperties.ISSUER, out var issuer) != true 
            || string.IsNullOrWhiteSpace(issuer))
            return new Failure<LoginOrchestrationError>(
                new LoginOrchestrationError.ValidationError("Issuer property not found")
            );
        
        if (model.Principal is null) 
            return new Failure<LoginOrchestrationError>(
                new LoginOrchestrationError.ValidationError("Principal not found")
            );

        // validate tenant
        var tenantIdOption = await loginService.ValidateLoginAsync(
            attemptId, issuer, model.Principal, model.Scheme, cancellationToken
        );

        if (tenantIdOption.IsNone)
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.ExternalLoginValidationError.Instance);
        
        var authResult = tenantIdOption.Val;

        // resolve user
        var resolution = await resolutionService.ResolveAsync(
            authResult, cancellationToken
        );

        // provision user if needed
        NexusOption<IdentityCouple> resolutionResult = resolution switch
        {
            IdentityResolutionResult.Resolved(var userId, var tenantUserId) => 
                new IdentityCouple(userId, tenantUserId),
            IdentityResolutionResult.RequireProvisioning provisionPolicy=> 
                await provisioningService.ProvisionAsync(authResult, provisionPolicy, cancellationToken),
            IdentityResolutionResult.Denied => 
                None.Instance
        };
        
        if (resolutionResult.IsNone)
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.IdentityResolutionError.Instance);

        var identity = resolutionResult.Val;
        
        // create session
        var session = await sessionService.CreateSessionAsync(
            identity.TenantUserId, attemptId, cancellationToken
        );
        
        if (session.IsNone)
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.SessionCreationError.Instance);

        return new LoginOrchestrationResult(
            UserId: identity.UserId,
            SessionId: session.Val,
            TenantUserId: identity.TenantUserId,
            TenantId: authResult.TenantId
        );
    }
}