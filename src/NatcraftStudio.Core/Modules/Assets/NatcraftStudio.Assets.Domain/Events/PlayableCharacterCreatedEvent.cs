using NatcraftStudio.Assets.Domain.Common;
using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Assets.Domain.Events;

public record PlayableCharacterCreatedEvent : IDomainEvent
{
    public required Guid EventId { get; init; }
    public required DateTime OccurredOn { get; init; }
    public required AssetId AssetId { get; init; }
    public required string UserId { get; init; }
}