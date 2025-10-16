using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Domain.Campaigns.Events;

public record CampaignHasBeenCreatedEvent : IDomainEvent
{
    public CampaignId CampaignId { get; init; }
    public required Guid EventId { get; init; }
    public required DateTime OccurredOn { get; init; }
}