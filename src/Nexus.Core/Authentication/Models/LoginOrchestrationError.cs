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
        public static ExternalLoginValidationError Instance = new();
    };
    public record IdentityResolutionError
    {
        public static IdentityResolutionError Instance = new();
    };
    public record SessionCreationError
    {
        public static SessionCreationError Instance = new();
    };
    public record ValidationError: NexusError
    {
        public static ValidationError Instance = new();
    };
}