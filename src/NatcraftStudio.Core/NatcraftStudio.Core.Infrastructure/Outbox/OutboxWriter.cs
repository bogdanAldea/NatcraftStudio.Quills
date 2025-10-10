using System.Text.Json;
using NatcraftStudio.Core.Infrastructure.Context;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Core.Infrastructure.Outbox;

public class OutboxWriter : IOutboxWriter
{
    private readonly EventMapper _mapper;
    private readonly InfrastructureDbContext _context;

    public OutboxWriter(EventMapper mapper, InfrastructureDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task WriteMessagesAsync(IReadOnlyCollection<IDomainEvent> events, CancellationToken cancellationToken)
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
        
        await _context.AddOutboxMessagesAsync(outboxMessages, cancellationToken);
    }
}