using NatcraftStudio.Campaign.Domain.Campaigns.Events;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;

namespace NatcraftStudio.Campaign.Application.EventMessages;

public record CampaignHasBeenCreatedEventMessage : IEventMessage
{
    public required Guid EventId { get; set; }
    public required Guid CampaignId { get; set; }
    public required DateTime OccurredOn { get; init; }
    
    public static IEventMessage FromDomainEvent(CampaignHasBeenCreatedEvent @event)
    {
        return new CampaignHasBeenCreatedEventMessage
        {
            EventId = @event.EventId,
            OccurredOn = @event.OccurredOn,
            CampaignId = @event.CampaignId.Value,
        };
    }
}