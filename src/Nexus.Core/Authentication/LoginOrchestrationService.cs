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
        // validate claims
        if (model.Properties?.Items.TryGetValue(ApplicationAuthProperties.ATTEMPT, out var value) != true ||
            !Guid.TryParse(value, out var attemptId))
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.ValidationError.Instance);

        if (model.Properties?.Items.TryGetValue(ApplicationAuthProperties.ISSUER, out var issuer) != true 
            || string.IsNullOrWhiteSpace(issuer))
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.ValidationError.Instance);
        
        if (model.Principal is null) 
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.ValidationError.Instance);

        var subject = model.Principal.FindFirst("sub")?.Value;
        
        if (subject is null)
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.ValidationError.Instance);
        // validate tenant
        var tenantIdOption = await loginService.ValidateLoginAsync(
            attemptId, model.Principal, model.Scheme, cancellationToken
        );

        if (tenantIdOption.IsNone)
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.ExternalLoginValidationError.Instance);

        var authResult = new AuthenticationResult(
            Issuer: issuer,
            Subject: subject,
            Email: model.Principal.FindFirst(ClaimTypes.Email)?.Value,
            FirstName: model.Principal.FindFirst(ClaimTypes.GivenName)?.Value,
            LastName: model.Principal.FindFirst(ClaimTypes.Surname)?.Value,
            TenantId: tenantIdOption.Val, 
            AttemptId: attemptId
        );

        // resolve user
        var resolution = await resolutionService.ResolveAsync(
            authResult, cancellationToken
        );

        if (resolution is not IdentityResolutionResult.Resolved(var userId, var tenantUserId))
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.IdentityResolutionError.Instance);
        
        // provision user
        await provisioningService.ProvisionAsync(cancellationToken);
        
        var session = await sessionService.CreateSessionAsync(
            tenantUserId, attemptId, cancellationToken
        );
        
        if (session.IsNone)
            return new Failure<LoginOrchestrationError>(LoginOrchestrationError.SessionCreationError.Instance);


        return new LoginOrchestrationResult(
            UserId: userId,
            SessionId: session.Val,
            TenantUserId: tenantUserId,
            TenantId: authResult.TenantId
        );
    }
}