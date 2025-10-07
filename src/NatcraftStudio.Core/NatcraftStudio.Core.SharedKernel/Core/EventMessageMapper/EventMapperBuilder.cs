using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;

public sealed class EventMessageMappingBuilder
{
    private readonly Dictionary<Guid, Func<IDomainEvent, IEventMessage>> _map = new();

    public void Map<TDomainEvent>(Guid id, Func<TDomainEvent, IEventMessage> map)
        where TDomainEvent : IDomainEvent
    {
        if (_map.ContainsKey(id))
            throw new InvalidOperationException($"Duplicate mapping for {id}");

        _map[id] = @event =>
        {
            if (@event is not TDomainEvent domainEvent)
                throw new InvalidCastException(
                    $"Event {@event.GetType().Name} does not match mapping for {typeof(TDomainEvent).Name}.");

            return map(domainEvent);
        };
    }

    internal IReadOnlyDictionary<Guid, Func<IDomainEvent, IEventMessage>> Build() => _map;
}