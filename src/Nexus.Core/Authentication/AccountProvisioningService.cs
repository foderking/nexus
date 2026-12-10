using Nexus.Core.Authentication.Models;

namespace Nexus.Core.Authentication;

public class AccountProvisioningService
{
    public Task ProvisionAsync(
        //AuthenticationResult result, IdentityResolutionResult.RequireProvisioning provisionPolicy,
        CancellationToken cancellationToken
    ) {
        //TODO record provisioning, account linking, membership rejection
        return Task.CompletedTask;
    }
}