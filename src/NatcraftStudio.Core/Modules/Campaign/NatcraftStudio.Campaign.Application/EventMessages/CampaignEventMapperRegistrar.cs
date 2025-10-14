using NatcraftStudio.Campaign.Domain.Campaigns.Events;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;

namespace NatcraftStudio.Campaign.Application.EventMessages;

public class CampaignEventMapperRegistrar : IEventMessageMapperRegistrar
{
    public void Register(EventMessageMappingBuilder builder)
    {
        builder.Map<CampaignHasBeenCreatedEvent>(
            DomainEventIds.CampaignCreatedId,
            CampaignHasBeenCreatedEventMessage.FromDomainEvent);
    }
}