using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Core.SharedKernel.Core.Outbox;

public interface IOutboxWriter
{
    public Task WriteMessagesAsync(IReadOnlyCollection<IDomainEvent> events, CancellationToken cancellationToken);
}