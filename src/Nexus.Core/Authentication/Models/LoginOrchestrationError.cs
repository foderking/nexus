using Nexus.Core.Models;

namespace Nexus.Core.Authentication.Models;

public abstract record LoginOrchestrationError: NexusError
{
    private LoginOrchestrationError(){}

    public record ExternalLoginValidationError : LoginOrchestrationError
    {
        public static ExternalLoginValidationError Instance = new();
    };
    public record IdentityResolutionError : LoginOrchestrationError
    {
        public static IdentityResolutionError Instance = new();
    };
    public record SessionCreationError : LoginOrchestrationError
    {
        public static SessionCreationError Instance = new();
    };
}