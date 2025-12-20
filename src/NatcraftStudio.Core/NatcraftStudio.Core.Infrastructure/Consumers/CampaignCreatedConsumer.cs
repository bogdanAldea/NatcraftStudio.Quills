using MassTransit;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.WriteService;
using NatcraftStudio.Game.Contracts.Campaigns.Messages;

namespace NatcraftStudio.Core.Infrastructure.Consumers;

public class CampaignCreatedConsumer : IConsumer<CampaignCreatedEventMessage>
{
    private readonly ILibraryWriteService _libraryWriteService;

    public CampaignCreatedConsumer(ILibraryWriteService libraryWriteService)
    {
        _libraryWriteService = libraryWriteService;
    }

    public async Task Consume(ConsumeContext<CampaignCreatedEventMessage> context)
    {
        var request = new LibraryRequest
        {
            Name = "Untitled Library",
            CampaignId = context.Message.CampaignId,
            CreatedByUser = context.Message.CreatorId,
            AllowedAssets = new List<AllowedAssetRequest>()
        };

        await _libraryWriteService.CreateDefaultLibrary(request, CancellationToken.None);
    }
}