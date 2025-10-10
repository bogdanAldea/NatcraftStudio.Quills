using MassTransit;
using MediatR;
using NatcraftStudio.Assets.Application.EventMessages;
using NatcraftStudio.Campaign.Application.Features.Players.CreateCharacterForPlayer;
using NatcraftStudio.Campaign.Domain.Identifiers;

namespace NatcraftStudio.Core.Infrastructure.Consumers;

public class PlayableCharacterCreatedConsumer : IConsumer<PlayableCharacterCreatedEventMessage>
{
    private readonly IMediator _mediator;

    public PlayableCharacterCreatedConsumer(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<PlayableCharacterCreatedEventMessage> context)
    {
        var command = new CreateCharacterForPlayerCommand
        {
            CharacterId = new CharacterId(context.Message.AssetId),
            UserIdentity = context.Message.UserId,
        };
        
        await _mediator.Send(command);
    }
}