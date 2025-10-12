using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;

public class EventMessageMapper
{
    private readonly IReadOnlyDictionary<Guid, Func<IDomainEvent, IEventMessage>> _mappings;

    public EventMessageMapper(IEnumerable<IEventMessageMapperRegistrar> registrars)
    {
        var builder = new EventMessageMappingBuilder();

        foreach (var registrar in registrars)
            registrar.Register(builder);

        _mappings = builder.Build();
    }

    public IReadOnlyList<IEventMessage> Map(IEnumerable<IDomainEvent> events)
    {
        var list = new List<IEventMessage>();
        foreach (var e in events)
        {
            if (_mappings.TryGetValue(e.EventId, out var map))
                list.Add(map(e));
        }
        return list;
    }
}