using Nexus.Core.Models;

namespace Nexus.Core.Authentication.Models;

public union LoginOrchestrationError(
    LoginOrchestrationError.ExternalLoginValidationError,
    LoginOrchestrationError.IdentityResolutionError,
    LoginOrchestrationError.SessionCreationError,
    LoginOrchestrationError.ValidationError
): NexusError
{
    public record ExternalLoginValidationError
    {
        public static readonly ExternalLoginValidationError Instance = new();
    };
    public record IdentityResolutionError
    {
        public static readonly IdentityResolutionError Instance = new();
    };
    public record SessionCreationError
    {
        public static readonly SessionCreationError Instance = new();
    };
    public record ValidationError(string Message);

    public override string ToString() =>
        this switch
        {
            ExternalLoginValidationError _ => 
                "LoginOrchestrationError[ExternalLoginValidationError]",
            IdentityResolutionError _ =>
                "LoginOrchestrationError[IdentityResolutionError]",
            SessionCreationError _ =>
                "LoginOrchestrationError[SessionCreationError]",
            ValidationError(var m) =>
                $"LoginOrchestrationError[ValidationError={m}]"
        };
}