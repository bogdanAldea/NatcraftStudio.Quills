using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;
using NatcraftStudio.Library.Domain.Assets.Events;

namespace NatcraftStudio.Library.Application.EventMessages;

public record PlayableCharacterCreatedEventMessage : IEventMessage
{
    public required Guid EventId { get; init; }
    public required DateTime OccurredOn { get; init; }
    public required Guid AssetId { get; init; }
    public required string UserId { get; init; }

    public static IEventMessage FromDomainEvent(CharacterAssetCreatedEvent @event)
    {
        return new PlayableCharacterCreatedEventMessage
        {
            EventId = @event.EventId,
            OccurredOn = @event.OccurredOn,
            AssetId = @event.AssetId.Value,
            UserId = @event.UserId,
        };
    }
    
}