using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Tests.Authentication;

public class TenantSeedFixture(PostgresDatabaseFixture _fixture): IAsyncLifetime//, IClassFixture<PostgresDatabaseFixture>
{
    public string RootTenant = _fixture.RootTenant;
    public NexusDbContext DbContext = _fixture.GetDbContext;
    public string ActiveTenant = "random-active";
    public string InactiveTenant = "random-inactive";
    public IdentityProviderType ActiveTenantDisabledProvider = IdentityProviderType.Microsoft;
    public IdentityProviderType ActiveTenantEnabledProvider = IdentityProviderType.Google;
    
    public async Task InitializeAsync() {
        var dbContext = _fixture.GetDbContext;
        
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
        dbContext.Set<Tenant>().AddRange(inActiveTenant, activeTenant);
        
        dbContext.Set<TenantIdentityProvider>().AddRange(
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
                Configuration = new TenantProviderConfiguration.Microsoft(Guid.Empty) 
            }
        );
        await dbContext.SaveChangesAsync();
    }
    
    public Task DisposeAsync() {
        return Task.CompletedTask;  
    }
}