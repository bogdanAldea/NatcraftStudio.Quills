namespace NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}