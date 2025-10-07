using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;

public class EventDispatcher
{
    private readonly IReadOnlyDictionary<Guid, Func<IDomainEvent, IEventMessage>> _mappings;

    public EventDispatcher(IEnumerable<IEventMessageMapperRegistrar> contributors)
    {
        var builder = new EventMessageMappingBuilder();

        foreach (var contributor in contributors)
            contributor.Register(builder);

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