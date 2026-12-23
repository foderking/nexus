using Microsoft.EntityFrameworkCore;
using Nexus.Core.Authentication.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Authentication;

public class IdentityResolutionService(NexusDbContext dbContext)
{
    public async Task<IdentityResolutionResult> ResolveAsync(AuthenticationResult result, CancellationToken cancellationToken) {
        var idResult = (await dbContext.Database.SqlQueryRaw<IdentityQueryResult>("""
            SELECT 
                ei.id As external_id,
                u.id AS user_id, 
                u.status AS user_status, 
                tu.id AS tenant_user_id,
                tu.status AS tenant_user_status
            FROM id.external_identity ei 
            LEFT JOIN id.user u 
                ON u.id = ei.user_id
            LEFT JOIN id.tenant_user tu 
                ON tu.user_id = ei.user_id AND tu.tenant_id = {0}
            WHERE ei.issuer = {1} AND ei.subject = {2}
        """, result.TenantId, result.Issuer, result.Subject)
            .ToListAsync(cancellationToken))
            .SingleOrDefault();
        
        if (idResult is null)
            return new IdentityResolutionResult.RequireProvisioning(
                IdentityResolutionResult.ProvisioningType.NoExternalIdentity
            );
        if (idResult.TenantUserId is null || idResult.UserId is null)
            return new IdentityResolutionResult.RequireProvisioning(
                IdentityResolutionResult.ProvisioningType.NoTenantMembership
            );
        
        if (idResult.UserStatus != UserStatus.Active || idResult.TenantUserStatus != TenantUserStatus.Active)
            return new IdentityResolutionResult.Denied();


        return new IdentityResolutionResult.Resolved(idResult.UserId.Value, idResult.TenantUserId.Value);
    }
}