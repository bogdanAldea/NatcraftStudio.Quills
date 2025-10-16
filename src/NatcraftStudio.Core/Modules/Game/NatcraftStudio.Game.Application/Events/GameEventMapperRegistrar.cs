using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Events;

namespace NatcraftStudio.Game.Application.Events;

public class GameEventMapperRegistrar : IEventMapperRegistrar
{
    public void Register(EventMessageMappingBuilder builder)
    {
        builder.Map<CampaignCreatedEvent>(
            DomainEventIds.CampaignCreatedId,
            CampaignCreatedEventMessage.FromDomainEvent);
    }
}