using System.Text.Json;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Core.Infrastructure.Outbox;

public class OutboxWriter : IOutboxWriter
{
    private readonly EventMapper _mapper;

    public OutboxWriter(EventMapper mapper)
    {
        _mapper = mapper;
    }

    public IReadOnlyCollection<OutboxMessage> WriteMessages(IReadOnlyCollection<IDomainEvent> events)
    {
        var messages = _mapper.Map(events);
        var outboxMessages = new List<OutboxMessage>();

        foreach (var message in messages)
        {
            var type = message.GetType();
            var serializedMessage = JsonSerializer.Serialize(message, type);
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                OccuredOnDate = message.OccurredOn,
                Payload = serializedMessage,
            };
            
            outboxMessages.Add(outboxMessage);
        }
        
        return outboxMessages;
    }
}