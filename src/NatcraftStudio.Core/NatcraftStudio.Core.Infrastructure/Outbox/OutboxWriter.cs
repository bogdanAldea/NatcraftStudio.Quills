using System.Text.Json;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Core.Infrastructure.Outbox;

public class OutboxWriter : IOutboxWriter
{
    private readonly EventMessageMapper _messageMapper;

    public OutboxWriter(EventMessageMapper messageMapper)
    {
        _messageMapper = messageMapper;
    }

    public IReadOnlyCollection<OutboxMessage> WriteMessages(IReadOnlyCollection<IDomainEvent> events)
    {
        var messages = _messageMapper.Map(events);
        var outboxMessages = new List<OutboxMessage>();

        foreach (var message in messages)
        {
            var type = message.GetType();
            var serializedMessage = JsonSerializer.Serialize(message, type);
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                OccuredOnDate = message.OccurredOn,
                MessageType = type.AssemblyQualifiedName!,
                Payload = serializedMessage,
            };
            
            outboxMessages.Add(outboxMessage);
        }
        
        return outboxMessages;
    }
}