namespace NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}