using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Library.Domain.Assets.Events;
using NatcraftStudio.Library.Domain.Common;

namespace NatcraftStudio.Library.Application.EventMessages;

public class AssetEventMapperRegistrar : IEventMessageMapperRegistrar
{
    public void Register(EventMessageMappingBuilder builder)
    {
        builder.Map<CharacterAssetCreatedEvent>(
            DomainEventIds.PlayableCharacterCreatedId,
            PlayableCharacterCreatedEventMessage.FromDomainEvent);
    }
}