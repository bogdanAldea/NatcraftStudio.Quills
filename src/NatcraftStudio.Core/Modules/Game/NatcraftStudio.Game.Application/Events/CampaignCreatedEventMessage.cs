using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;
using NatcraftStudio.Game.Domain.Campaigns.Events;

namespace NatcraftStudio.Game.Application.Events;

public record CampaignCreatedEventMessage : IEventMessage
{
    public Guid EventId { get; set; }
    public required Guid CampaignId { get; set; }
    public DateTime OccurredOn { get; init; }
    
    public static IEventMessage FromDomainEvent(CampaignCreatedEvent @event)
    {
        return new CampaignCreatedEventMessage
        {
            EventId = @event.EventId,
            OccurredOn = @event.OccurredOn,
            CampaignId = @event.CampaignId.Value,
        };
    }
}