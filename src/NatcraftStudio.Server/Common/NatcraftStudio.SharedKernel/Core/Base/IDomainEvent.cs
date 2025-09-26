namespace NatcraftStudio.SharedKernel.Core.Base;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}