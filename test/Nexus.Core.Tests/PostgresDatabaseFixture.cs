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
    public string ConnectionString => _postgresContainer.GetConnectionString();

    public async Task InitializeAsync() {
        await _postgresContainer.StartAsync();

        await using var context = GetDbContext();
        
        await context.Database.MigrateAsync();
    }

    public NexusDbContext GetDbContext() {
        
        var configureOptions = DatabaseSetup.Configure(_postgresContainer.GetConnectionString());
        
        var options = new DbContextOptionsBuilder<NexusDbContext>();
        
        configureOptions(options);
        
        return new NexusDbContext(options.Options);
    }

    
    public async Task DisposeAsync() {
        await _postgresContainer.DisposeAsync();
    }
}