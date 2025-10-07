using NatcraftStudio.Core.SharedKernel.Core.Outbox;

namespace NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

public interface IInfrastructureDbContext
{
    Task<IReadOnlyList<OutboxMessage>> GetUnprocessedOutboxMessages(int batchSize, CancellationToken cancellationToken);
    
    Task<int> AddOutboxMessagesAsync(IReadOnlyList<OutboxMessage> outboxMessages, CancellationToken cancellationToken);
    
    Task SaveAsync(CancellationToken cancellationToken);
}