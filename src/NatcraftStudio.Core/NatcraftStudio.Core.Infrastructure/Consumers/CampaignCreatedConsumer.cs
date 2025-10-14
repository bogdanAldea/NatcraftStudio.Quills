using MassTransit;
using MediatR;
using NatcraftStudio.Assets.Application.Features.Definitions;
using NatcraftStudio.Assets.Domain.Common;
using NatcraftStudio.Campaign.Application.EventMessages;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;
using NatcraftStudio.Library.Application.Feature.CreateInitialLibrary;

namespace NatcraftStudio.Core.Infrastructure.Consumers;

public class CampaignCreatedConsumer : IConsumer<CampaignHasBeenCreatedEventMessage>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;

    public CampaignCreatedConsumer(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
    }

    public async Task Consume(ConsumeContext<CampaignHasBeenCreatedEventMessage> context)
    {
        var assetDefinitionCommand = new CreateAssetDefinitionsCommand
        {
            CampaignId = context.Message.CampaignId,
        };

        var initialLibraryCommand = new CreateInitialLibraryCommand
        {
            CampaignId = context.Message.CampaignId,
        };
        
        var definitionsTask =  _mediator.Send(assetDefinitionCommand);
        var initialLibraryTask =  _mediator.Send(initialLibraryCommand);

        await Task.WhenAll(definitionsTask, initialLibraryTask);
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);
    }
}