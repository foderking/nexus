using Nexus.Core.Authentication.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Tests.Authentication;

public class TenantSeedFixture(PostgresDatabaseFixture _fixture): IAsyncLifetime
{
    public string RootTenant = _fixture.RootTenant;
    public string RootTenantAuthScheme = AuthenticationSchemes.Google;
    public NexusDbContext DbContext => _fixture.GetDbContext();
    public string ActiveTenant = $"random-active-{Guid.NewGuid()}";
    public string InactiveTenant = $"random-inactive-{Guid.NewGuid()}";
    public string NoConfigTenant = $"no-configuration-{Guid.NewGuid()}";
    public IdentityProviderType RootTenantProvider = IdentityProviderType.Google;
    public IdentityProviderType InactiveTenantProvider = IdentityProviderType.Google;
    public IdentityProviderType ActiveTenantDisabledProvider = IdentityProviderType.Microsoft;
    public IdentityProviderType ActiveTenantEnabledProvider = IdentityProviderType.Google;
    public IdentityProviderType NoConfigTenantProvider = IdentityProviderType.Google;
    
    public async Task InitializeAsync() {
        await using var context = _fixture.GetDbContext();
        
        var inActiveTenant = new Tenant
        {
            Id = Guid.CreateVersion7(),
            Name = "Random Inactive University",
            Slug = InactiveTenant,
            Status = TenantStatus.Disabled,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        var activeTenant = new Tenant
        {
            Id = Guid.CreateVersion7(),
            Name = "Random Active University",
            Slug = ActiveTenant,
            Status = TenantStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        var tenantWithoutConfiguration = new Tenant
        {
            Id = Guid.CreateVersion7(),
            Name = "Random Active University",
            Slug = NoConfigTenant,
            Status = TenantStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow,
        };
        context.Set<Tenant>().AddRange(inActiveTenant, activeTenant, tenantWithoutConfiguration);
        
        context.Set<TenantIdentityProvider>().AddRange(
            new TenantIdentityProvider
            {
                TenantId = activeTenant.Id,
                IdentityProviderId = _fixture.GoogleProvider,
                Enabled = true,
                Configuration = new TenantProviderConfiguration.Google(["based.com"])
            },
            new TenantIdentityProvider
            {
                TenantId = activeTenant.Id,
                IdentityProviderId = _fixture.MicrosoftProvider,
                Enabled = false,
                Configuration = new TenantProviderConfiguration.Microsoft(Guid.Empty)
            },
            new TenantIdentityProvider
            {
                TenantId = inActiveTenant.Id,
                IdentityProviderId = _fixture.GoogleProvider,
                Enabled = true,
                Configuration = new TenantProviderConfiguration.Google(["based.com"]) 
            },
            new TenantIdentityProvider
            {
                TenantId = tenantWithoutConfiguration.Id,
                IdentityProviderId = _fixture.GoogleProvider,
                Enabled = true,
                Configuration = null
            }
        );
        await context.SaveChangesAsync();
    }
    
    public Task DisposeAsync() {
        return Task.CompletedTask;
    }
}