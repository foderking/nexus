using Nexus.Core.Authentication;
using Nexus.Core.Authentication.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Tests.Authentication;

[Collection(PostgresCollection.Name)]
public class IdentityResolutionTests: IClassFixture<TenantSeedFixture>, IDisposable, IAsyncDisposable
{
    private readonly TenantSeedFixture _tenantSeed;
    private readonly NexusDbContext _dbContext;
    private readonly IdentityResolutionService identityResolutionService;
    
    public IdentityResolutionTests(TenantSeedFixture tenantSeed) {
        _tenantSeed = tenantSeed;
        _dbContext = tenantSeed.DbContext;
        identityResolutionService = new(_dbContext);
    }
    
    public void Dispose() {
        _dbContext.Dispose();
    }

    public async ValueTask DisposeAsync() {
        await _dbContext.DisposeAsync();
    }

    [Fact]
    public async Task ValidUserIsResolved() {
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            DisplayName = "random",
            Status = UserStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "asdfk",
            Slug = $"teant-{Guid.NewGuid()}",
            Status = TenantStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
        var tenantUser = new TenantUser
        {
            Status = TenantUserStatus.Active,
            JoinedAt = DateTimeOffset.UtcNow,
            TenantId = tenant.Id,
            UserId = user.Id,
        };

        var externalIdentity = new ExternalIdentity
        {
            Id = Guid.CreateVersion7(),
            Issuer = $"issuer-{Guid.NewGuid()}",
            Subject = Guid.NewGuid().ToString(),
            CreatedAt = default,
            IdentityProviderId = _tenantSeed.GoogleProvider,
            UserId = user.Id
        };

        _dbContext.Set<User>().Add(user);
        _dbContext.Set<ExternalIdentity>().Add(externalIdentity);
        _dbContext.Set<TenantUser>().Add(tenantUser);
        _dbContext.Set<Tenant>().Add(tenant);
        await _dbContext.SaveChangesAsync();

        var result = await identityResolutionService.ResolveAsync(
            new AuthenticationResult(
                externalIdentity.Issuer,
                externalIdentity.Subject,
                "", "", tenant.Id, Guid.NewGuid()
            ), CancellationToken.None
        );
        Assert.Equal(new IdentityResolutionResult.Resolved(user.Id, tenantUser.Id), result);
    }

    [Fact]
    public async Task InactiveUserIsDenied() {
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            DisplayName = "random",
            Status = UserStatus.Inactive,
            CreatedAt = DateTimeOffset.UtcNow
        };
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "asdfk",
            Slug = $"teant-{Guid.NewGuid()}",
            Status = TenantStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
        var tenantUser = new TenantUser
        {
            Status = TenantUserStatus.Active,
            JoinedAt = DateTimeOffset.UtcNow,
            TenantId = tenant.Id,
            UserId = user.Id,
        };
        
        var externalIdentity = new ExternalIdentity
        {
            Id = Guid.CreateVersion7(),
            Issuer = $"issuer-{Guid.NewGuid()}",
            Subject = Guid.NewGuid().ToString(),
            CreatedAt = default,
            IdentityProviderId = _tenantSeed.GoogleProvider,
            UserId = user.Id
        };

        _dbContext.Set<User>().Add(user);
        _dbContext.Set<ExternalIdentity>().Add(externalIdentity);
        _dbContext.Set<TenantUser>().Add(tenantUser);
        _dbContext.Set<Tenant>().Add(tenant);
        await _dbContext.SaveChangesAsync();

        var result = await identityResolutionService.ResolveAsync(
            new AuthenticationResult(
                externalIdentity.Issuer,
                externalIdentity.Subject,
                "", "", tenant.Id, Guid.NewGuid()
            ), CancellationToken.None
        );
        Assert.Equal(new IdentityResolutionResult.Denied(), result);
    }

    [Fact]
    public async Task InactiveTenantMembershipIsDenied() {
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            DisplayName = "random",
            Status = UserStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "asdfk",
            Slug = $"teant-{Guid.NewGuid()}",
            Status = TenantStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
        var tenantUser = new TenantUser
        {
            Status = TenantUserStatus.Suspended,
            JoinedAt = DateTimeOffset.UtcNow,
            TenantId = tenant.Id,
            UserId = user.Id,
        };
        
        var externalIdentity = new ExternalIdentity
        {
            Id = Guid.CreateVersion7(),
            Issuer = $"issuer-{Guid.NewGuid()}",
            Subject = Guid.NewGuid().ToString(),
            CreatedAt = default,
            IdentityProviderId = _tenantSeed.GoogleProvider,
            UserId = user.Id
        };

        _dbContext.Set<User>().Add(user);
        _dbContext.Set<ExternalIdentity>().Add(externalIdentity);
        _dbContext.Set<TenantUser>().Add(tenantUser);
        _dbContext.Set<Tenant>().Add(tenant);
        await _dbContext.SaveChangesAsync();

        var result = await identityResolutionService.ResolveAsync(
            new AuthenticationResult(
                externalIdentity.Issuer,
                externalIdentity.Subject,
                "", "", tenant.Id, Guid.NewGuid()
            ), CancellationToken.None
        );
        Assert.Equal(new IdentityResolutionResult.Denied(), result);
    }

    [Fact]
    public async Task MissingExternalIdentityRequiresProvisioning() {
        var result = await identityResolutionService.ResolveAsync(
            new AuthenticationResult(
                "issuer-deez-nutz",
                "subject-to-deez-nutz",
                "", "", Guid.NewGuid(), Guid.NewGuid()
            ), CancellationToken.None
        );
        Assert.Equal(new IdentityResolutionResult.RequireProvisioning(IdentityResolutionResult.ProvisioningType.NoExternalIdentity), result);
        
    }

    [Fact]
    public async Task MissingTenantMembershipRequiresProvisioning() {
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            DisplayName = "random",
            Status = UserStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
        var externalIdentity = new ExternalIdentity
        {
            Id = Guid.CreateVersion7(),
            Issuer = $"issuer-{Guid.NewGuid()}",
            Subject = Guid.NewGuid().ToString(),
            CreatedAt = default,
            IdentityProviderId = _tenantSeed.GoogleProvider,
            UserId = user.Id
        };

        _dbContext.Set<User>().Add(user);
        _dbContext.Set<ExternalIdentity>().Add(externalIdentity);
        await _dbContext.SaveChangesAsync();

        var result = await identityResolutionService.ResolveAsync(
            new AuthenticationResult(
                externalIdentity.Issuer,
                externalIdentity.Subject,
                "", "", Guid.NewGuid(), Guid.NewGuid()
            ), CancellationToken.None
        );
        Assert.Equal(new IdentityResolutionResult.RequireProvisioning(IdentityResolutionResult.ProvisioningType.NoTenantMembership), result);
    }
}