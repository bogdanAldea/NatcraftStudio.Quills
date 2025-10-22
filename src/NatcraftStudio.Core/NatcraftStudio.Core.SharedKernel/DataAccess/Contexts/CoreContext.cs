using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;

namespace NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

public abstract class CoreContext : DbContext
{
    private readonly IOutboxWriter? _outboxWriter;
    
    public CoreContext(DbContextOptions options) : base(options)
    {
        Console.WriteLine($"CoreDbContext(optionsOnly) ctx: {base.GetHashCode()}");
    }
    
    protected CoreContext(DbContextOptions options, IOutboxWriter outboxWriter) : base(options) 
    {
        _outboxWriter = outboxWriter ?? throw new ArgumentNullException(nameof(outboxWriter),
            "IOutboxWriter was null when constructing the DbContext.");
        
        Console.WriteLine($"CoreDbContext(outboxWriter) ctx: {base.GetHashCode()}");
    }
    
    protected virtual string Schema => "Core";

    public virtual DbSet<OutboxMessage> OutboxMessages { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        if (!string.IsNullOrWhiteSpace(Schema))
        {
            modelBuilder.HasDefaultSchema(Schema);
        }
        
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<OutboxMessage>(cfg =>
        {
            cfg.ToTable("OutboxMessages", schema: "Infrastructure", tb => tb.ExcludeFromMigrations());
            cfg.HasKey(x => x.Id);
        });
        
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
    
    public override int SaveChanges()
    {
        EnqueueOutboxMessages();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        EnqueueOutboxMessages();
        return await base.SaveChangesAsync(cancellationToken);
    }
    
    private void EnqueueOutboxMessages()
    {
        if (_outboxWriter is null)
        {
            return;
        }

        var aggregateEntries = ChangeTracker
            .Entries<AggregateRoot>()
            .ToList();

        var domainEvents = aggregateEntries
            .Select(entry => entry.Entity)
            .SelectMany(entity => entity.DomainEvents)
            .ToList();

        if (domainEvents.Count > 0)
        {
            var messages = _outboxWriter.WriteMessages(domainEvents);

            OutboxMessages.AddRange(messages);

            foreach (var entry in aggregateEntries)
            {
                entry.Entity.ClearDomainEvents();
            }
        }
    }
}