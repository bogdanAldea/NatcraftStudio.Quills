using MassTransit;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.WriteService;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Messages;

namespace NatcraftStudio.Core.Infrastructure.Consumers;

public class CampaignCreatedConsumer : IConsumer<CampaignCreatedEventMessage>
{
    private readonly ILibraryWriteService _libraryWriteService;
    private readonly IUserSessionService _userSessionService;

    public CampaignCreatedConsumer(ILibraryWriteService libraryWriteService, 
        IUserSessionService userSessionService)
    {
        _libraryWriteService = libraryWriteService;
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

        await _libraryWriteService.CreateDefaultLibrary(request, CancellationToken.None);
    }
}