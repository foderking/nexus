using Microsoft.EntityFrameworkCore;
using Nexus.Core.Authentication.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Authentication;

public class IdentityResolutionService(NexusDbContext dbContext)
{
    public async Task<IdentityResolutionResult> ResolveAsync(AuthenticationResult result, CancellationToken cancellationToken) {
        var extId = await dbContext.ReadOnly<ExternalIdentity>()
            .Where(x => 
                x.Issuer == result.Issuer &&
                x.Subject == result.Subject
            )
            .Select(x => new { x.UserId })
            .SingleOrDefaultAsync(cancellationToken);
        
        if (extId is null)
            return new IdentityResolutionResult.RequireProvisioning(
                IdentityResolutionResult.ProvisioningType.NoExternalIdentity
            );
        
        var user = await dbContext.ReadOnly<User>()
            .Where(x => x.Id == extId.UserId)
            .Select(x => new
            {
                x.Status, 
                TenantMember = x.Tenants
                    .Where(t => t.TenantId == result.TenantId)
                    .Select(t => new { t.Id, t.TenantId })
                    .SingleOrDefault()
            })
            .SingleOrDefaultAsync(cancellationToken);
        
        if (user is null)
            return new IdentityResolutionResult.Inconsistent();
        
        if (user.Status != UserStatus.Active)
            return new IdentityResolutionResult.Denied();

        if (user.TenantMember is null)
            return new IdentityResolutionResult.RequireProvisioning(
                IdentityResolutionResult.ProvisioningType.NoTenantMembership
            );
        
        return new IdentityResolutionResult.Resolved(extId.UserId, user.TenantMember.Id);
    }
}