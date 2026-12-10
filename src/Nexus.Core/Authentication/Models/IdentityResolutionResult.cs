namespace Nexus.Core.Authentication.Models;

public abstract record IdentityResolutionResult
{
    private IdentityResolutionResult(){}
    public record Resolved(Guid UserId, Guid TenantUserId) : IdentityResolutionResult;
    public record Denied() : IdentityResolutionResult;
    public record Inconsistent() : IdentityResolutionResult;
    public record RequireProvisioning(ProvisioningType type) : IdentityResolutionResult;

    public enum ProvisioningType
    {
        NoExternalIdentity,
        NoTenantMembership,
    }
}