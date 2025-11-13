namespace NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

public interface IEventMessage
{
    public DateTime OccurredOn { get; }
}