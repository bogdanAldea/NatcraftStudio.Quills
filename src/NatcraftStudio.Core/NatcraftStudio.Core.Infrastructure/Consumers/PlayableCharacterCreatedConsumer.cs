namespace NatcraftStudio.Core.Infrastructure.Consumers;

/*public class PlayableCharacterCreatedConsumer : IConsumer<PlayableCharacterCreatedEventMessage>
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
            UserIdentity = context.Message.CreatorId,
        };
        
        await _mediator.Send(command);
    }
}*/