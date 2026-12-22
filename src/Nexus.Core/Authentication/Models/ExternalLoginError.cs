using Nexus.Core.Models;

namespace Nexus.Core.Authentication.Models;

public union ExternalLoginError(ExternalLoginError.ValidTenantNotFound, ExternalLoginError.ConfigurationInvalid) : NexusError
{
    public record ValidTenantNotFound
    {
        public static readonly ValidTenantNotFound Instance = new();
    };

    public record ConfigurationInvalid
    {
        public static readonly ConfigurationInvalid Instance = new();
    };
}