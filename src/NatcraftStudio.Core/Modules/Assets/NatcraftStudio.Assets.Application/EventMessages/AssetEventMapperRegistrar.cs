using NatcraftStudio.Assets.Domain.Common;
using NatcraftStudio.Assets.Domain.Events;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;

namespace NatcraftStudio.Assets.Application.EventMessages;

public class AssetEventMapperRegistrar : IEventMessageMapperRegistrar
{
    public void Register(EventMessageMappingBuilder builder)
    {
        builder.Map<CharacterAssetCreatedEvent>(
            DomainEventIds.PlayableCharacterCreatedId,
            PlayableCharacterCreatedEventMessage.FromDomainEvent);
    }
}