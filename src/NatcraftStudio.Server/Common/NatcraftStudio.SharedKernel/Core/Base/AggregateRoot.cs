namespace NatcraftStudio.SharedKernel.Core.Base;

public abstract class AggregateRoot<TId> : IEntity<TId> where TId : struct
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;
    
    public TId Id { get; init; }

    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}