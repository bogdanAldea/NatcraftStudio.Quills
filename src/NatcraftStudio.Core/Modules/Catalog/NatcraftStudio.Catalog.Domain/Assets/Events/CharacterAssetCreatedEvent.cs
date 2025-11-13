using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Catalog.Domain.Assets.Events;

public record CharacterAssetCreatedEvent : IDomainEvent
{
    public required Guid EventId { get; init; }
    public required DateTime OccurredOn { get; init; }
    public required AssetId AssetId { get; init; }
    public required string UserId { get; init; }
}