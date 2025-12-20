using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Game.Contracts.Campaigns.Messages;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Events;

namespace NatcraftStudio.Game.Application.__Common.Events;

public class GameEventMapperRegistrar : IEventMapperRegistrar
{
    public void Register(EventMessageMappingBuilder builder)
    {
        builder.Map<CampaignCreatedEvent>(
            DomainEventIds.CampaignCreatedId, 
            @event => new CampaignCreatedEventMessage
            {
                EventId = @event.EventId,
                OccurredOn = @event.OccurredOn,
                CampaignId = @event.CampaignId.Value,
                CreatorId = @event.CreatorId
            });
    }
    
    
}