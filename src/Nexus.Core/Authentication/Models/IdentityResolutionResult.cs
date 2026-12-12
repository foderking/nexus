namespace Nexus.Core.Authentication.Models;

public union IdentityResolutionResult(
    IdentityResolutionResult.Resolved, 
    IdentityResolutionResult.Denied,
    IdentityResolutionResult.RequireProvisioning
)
{
    public sealed record Resolved(Guid UserId, Guid TenantUserId);
    public sealed record Denied();
    public sealed record RequireProvisioning(ProvisioningType type);

    public enum ProvisioningType
    {
        NoExternalIdentity,
        NoUser,
        NoTenantMembership,
    }
}