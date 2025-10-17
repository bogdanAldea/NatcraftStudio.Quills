using MassTransit;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Game.Contracts.Campaigns.Messages;

namespace NatcraftStudio.Core.Infrastructure.Consumers;

public class CampaignCreatedConsumer : IConsumer<CampaignCreatedEventMessage>
{
    private readonly ILibraryService _libraryService;

    public CampaignCreatedConsumer(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public async Task Consume(ConsumeContext<CampaignCreatedEventMessage> context)
    {
        var request = new NewLibraryRequest
        {
            CampaignId = context.Message.CampaignId,
        };

        await _libraryService.CreateDefaultLibrary(request, CancellationToken.None);
    }
}