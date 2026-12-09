using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Nexus.Database;

public class NexusDbContext(DbContextOptions<NexusDbContext> options): DbContext(options)
{
    public IQueryable<T> ReadOnly<T>() where T: class => Set<T>().AsNoTracking();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}