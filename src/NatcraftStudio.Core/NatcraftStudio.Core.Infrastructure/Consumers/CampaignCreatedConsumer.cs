using MassTransit;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Messages;

namespace NatcraftStudio.Core.Infrastructure.Consumers;

public class CampaignCreatedConsumer : IConsumer<CampaignCreatedEventMessage>
{
    private readonly ILibraryService _libraryService;
    private readonly IUserSessionService _userSessionService;

    public CampaignCreatedConsumer(ILibraryService libraryService, 
        IUserSessionService userSessionService)
    {
        _libraryService = libraryService;
        _userSessionService = userSessionService;
    }

    public async Task Consume(ConsumeContext<CampaignCreatedEventMessage> context)
    {
        var request = new LibraryRequest
        {
            Name = "Untitled Library",
            CampaignId = context.Message.CampaignId,
            CreatedByUser = _userSessionService.GetLogInIdentity(),
        };

        await _libraryService.CreateDefaultLibrary(request, CancellationToken.None);
    }
}