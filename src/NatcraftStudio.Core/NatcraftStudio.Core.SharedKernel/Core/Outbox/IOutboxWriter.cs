using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Core.SharedKernel.Core.Outbox;

public interface IOutboxWriter
{
    public IReadOnlyCollection<OutboxMessage> WriteMessages(IReadOnlyCollection<IDomainEvent> events);
}