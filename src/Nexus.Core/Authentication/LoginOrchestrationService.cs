using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;

namespace Nexus.Core.Authentication;

public class LoginOrchestrationService(
    ExternalLoginService loginService,
    IdentityResolutionService resolutionService,
    ApplicationSessionService sessionService,
    AccountProvisioningService provisioningService,
    TimeProvider timeProvider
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

        var subject = model.Principal.FindFirst("sub")?.Value;
        
        if (subject is null)
            return new Failure<LoginOrchestrationError>(
                new LoginOrchestrationError.ValidationError("Subject claim not found")
            );
        
        var email = model.Principal.FindFirst("email")?.Value
            ?? model.Principal.FindFirst("preferred_username")?.Value;
        
        var name = model.Principal.FindFirst("name")?.Value
            ?? email
            ?? model.Principal.FindFirst("preferred_username")?.Value
            ?? $"User{timeProvider.GetUtcNow().ToUnixTimeSeconds()}";
        
        // validate tenant
        var tenantIdOption = await loginService.ValidateLoginAsync(
            attemptId, model.Principal, model.Scheme, cancellationToken
        );

        if (tenantIdOption.IsNone)
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.ExternalLoginValidationError.Instance);
        
        var tenantId = tenantIdOption.Val;

        var authResult = new AuthenticationResult(
            Issuer: issuer,
            Subject: subject,
            Email: email,
            Name: name,
            TenantId: tenantId,
            AttemptId: attemptId
        );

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