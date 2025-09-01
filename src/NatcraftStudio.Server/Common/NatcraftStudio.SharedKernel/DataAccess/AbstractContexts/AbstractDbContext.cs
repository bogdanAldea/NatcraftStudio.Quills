using Microsoft.EntityFrameworkCore;

namespace NatcraftStudio.SharedKernel.DataAccess.AbstractContexts;

public abstract class AbstractDbContext : DbContext
{
    protected AbstractDbContext() {}

    protected AbstractDbContext(DbContextOptions options) : base(options) {}
    
    protected abstract string Schema { get; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        if (!string.IsNullOrWhiteSpace(Schema))
        {
            modelBuilder.HasDefaultSchema(Schema);
        }
        
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
    
    protected async Task SaveAsync(CancellationToken cancellationToken)
    {
        await SaveChangesAsync(cancellationToken);
    }
}