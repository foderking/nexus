using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;

namespace Nexus.Core.Authentication;

public class AccountProvisioningService
{
    public Task<NexusOption<IdentityCouple>> ProvisionAsync(
        AuthenticationResult result, IdentityResolutionResult.RequireProvisioning provisionPolicy,
        CancellationToken cancellationToken
    ) {
        //TODO record provisioning, account linking, membership rejection
        return Task.FromResult<NexusOption<IdentityCouple>>(None.Instance);
    }
}