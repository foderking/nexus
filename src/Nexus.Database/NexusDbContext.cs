using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Nexus.Database;

public class NexusDbContext(DbContextOptions<NexusDbContext> options): DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}