using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Campaign.Domain.Campaigns.Events;

public record CampaignHasBeenCreatedEvent : IDomainEvent
{
    public CampaignId CampaignId { get; init; }
    public required Guid EventId { get; init; }
    public required DateTime OccurredOn { get; init; }
}