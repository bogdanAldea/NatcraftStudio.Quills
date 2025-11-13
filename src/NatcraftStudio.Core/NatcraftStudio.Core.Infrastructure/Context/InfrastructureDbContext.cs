using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Core.Infrastructure.Context;

public class InfrastructureDbContext : CoreContext, IInfrastructureDbContext
{
    public InfrastructureDbContext(DbContextOptions<InfrastructureDbContext> options)
        : base(options) { }

    public InfrastructureDbContext(
        DbContextOptions<InfrastructureDbContext> options,
        IOutboxWriter outboxWriter)
        : base(options, outboxWriter) { }
    
    protected override string Schema => "Infrastructure";
    
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<OutboxMessage>(cfg =>
        {
            cfg.ToTable("OutboxMessages", "Infrastructure");
            cfg.HasKey(x => x.Id);
        });
    }
   
    public async Task<IReadOnlyList<OutboxMessage>> GetUnprocessedOutboxMessages(int batchSize, CancellationToken cancellationToken)
    {
        var outboxMessages = await OutboxMessages
            .Where(m => m.Status == OutboxStatus.Pending)
            .OrderBy(m => m.OccuredOnDate)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
        
        return outboxMessages;
    }

    public async Task<int> AddOutboxMessagesAsync(IReadOnlyList<OutboxMessage> outboxMessages, CancellationToken cancellationToken)
    {
        await OutboxMessages.AddRangeAsync(outboxMessages, cancellationToken);
        return await SaveChangesAsync(cancellationToken);
    }

    public async Task SaveAsync(CancellationToken cancellationToken)
    {
        await SaveChangesAsync(cancellationToken);
    }
}