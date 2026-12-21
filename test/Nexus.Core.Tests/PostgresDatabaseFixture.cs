using Microsoft.EntityFrameworkCore;
using Nexus.Core.Authentication.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Nexus.Core.Tests;

public class PostgresDatabaseFixture: IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgresContainer = new PostgreSqlBuilder("postgres:15-alpine").Build();
    
    private NexusDbContext? _context;

    public NexusDbContext GetDbContext =>
        _context ?? throw new Exception();

    public string RootTenant = "unibased";
    public Guid MicrosoftProvider = Guid.CreateVersion7();
    public Guid GoogleProvider = Guid.CreateVersion7();

    public string ConnectionString => _postgresContainer.GetConnectionString();


    public async Task InitializeAsync() {
        await _postgresContainer.StartAsync();

        var configureOptions = DatabaseSetup.Configure(_postgresContainer.GetConnectionString());
        
        var options = new DbContextOptionsBuilder<NexusDbContext>();
        
        configureOptions(options);
        
        _context = new NexusDbContext(options.Options);
        
        await _context.Database.MigrateAsync();
        await Setup(_context);
    }

    public async Task Setup(NexusDbContext context) {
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

        var tenant = new Tenant
        {
            Id = Guid.CreateVersion7(),
            Name = "Based University",
            Slug = RootTenant,
            Status = TenantStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        context.Set<IdentityProvider>().AddRange(googleProvider, microsoftProvider);
        context.Set<Tenant>().Add(tenant);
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
            }
        );
        await context.SaveChangesAsync();
    }
    
    public async Task DisposeAsync() {
        if (_context is not null)
            await _context.DisposeAsync();
        await _postgresContainer.DisposeAsync();
    }
}