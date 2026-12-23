using Nexus.Core.Authentication.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Tests.Authentication;

public class TenantSeedFixture(PostgresDatabaseFixture _fixture): IAsyncLifetime
{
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
    public string RootTenant = "unibased";
    public Guid MicrosoftProvider = Guid.CreateVersion7();
    public Guid GoogleProvider = Guid.CreateVersion7();
    
    public async Task InitializeAsync() {
        await using var context = _fixture.GetDbContext();
        
        #region Providers
        var googleProvider = new IdentityProvider
        {
            Id = GoogleProvider,
            Name = "Google Workspace",
            ProviderType = IdentityProviderType.Google,
            Scheme = AuthenticationSchemes.Google,
            CreatedAt = DateTimeOffset.UtcNow
        };
        
        var microsoftProvider = new IdentityProvider
        {
            Id = MicrosoftProvider,
            Name = "Microsoft Entra Id",
            ProviderType = IdentityProviderType.Microsoft,
            Scheme = AuthenticationSchemes.Microsoft,
            CreatedAt = DateTimeOffset.UtcNow
        };
        context.Set<IdentityProvider>().AddRange(googleProvider, microsoftProvider);
        #endregion

        #region Tenants
        var tenant = new Tenant
        {
            Id = Guid.CreateVersion7(),
            Name = "Based University",
            Slug = RootTenant,
            Status = TenantStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow,
        };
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
        context.Set<Tenant>().AddRange(tenant, inActiveTenant, activeTenant, tenantWithoutConfiguration);
        #endregion
        
        #region Identity Providers
        context.Set<TenantIdentityProvider>().AddRange(
            new TenantIdentityProvider
            {
                TenantId = tenant.Id,
                IdentityProviderId = googleProvider.Id,
                Enabled = true,
                Configuration = new TenantProviderConfiguration.Google(["based.com"])
            },
            new TenantIdentityProvider
            {
                TenantId = tenant.Id,
                IdentityProviderId = microsoftProvider.Id,
                Enabled = true,
                Configuration = new TenantProviderConfiguration.Microsoft(Guid.Empty) 
            },
            new TenantIdentityProvider
            {
                TenantId = activeTenant.Id,
                IdentityProviderId = GoogleProvider,
                Enabled = true,
                Configuration = new TenantProviderConfiguration.Google(["based.com"])
            },
            new TenantIdentityProvider
            {
                TenantId = activeTenant.Id,
                IdentityProviderId = MicrosoftProvider,
                Enabled = false,
                Configuration = new TenantProviderConfiguration.Microsoft(Guid.Empty)
            },
            new TenantIdentityProvider
            {
                TenantId = inActiveTenant.Id,
                IdentityProviderId = GoogleProvider,
                Enabled = true,
                Configuration = new TenantProviderConfiguration.Google(["based.com"]) 
            },
            new TenantIdentityProvider
            {
                TenantId = tenantWithoutConfiguration.Id,
                IdentityProviderId = GoogleProvider,
                Enabled = true,
                Configuration = null
            }
        );
        #endregion
        
        await context.SaveChangesAsync();
    }
    
    public Task DisposeAsync() {
        return Task.CompletedTask;
    }
}