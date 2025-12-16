using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

public abstract class BaseCampaignEndpoint<TRequest, TResponse>
    : Endpoint<TRequest, Results<Ok<TResponse>, ProblemHttpResult>> where TRequest : notnull
{
    protected readonly ICampaignWriteService _writeService;
    protected readonly ICampaignReadService _readService;
    protected readonly IUserSessionService _userSessionService;

    protected BaseCampaignEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService, 
        IUserSessionService userSessionService)
    {
        _writeService = writeService;
        _readService = readService;
        _userSessionService = userSessionService;
    }
    
    public override void Configure()
    {
        Method();

        if (UploadFiles)
        {
            Group<IgnorableCampaignGroup>();
            AllowFileUploads();
        }

        else
        {
            Group<CampaignGroup>();
        }
    }

    protected abstract void Method();

    protected Guid GetCampaignIdFromQuery()
    {
        return Query<Guid>("campaignId", false);
    }

    protected Guid GetCampaignIdFromRoute()
    {
        try
        {
            return Route<Guid>("campaignId");
        }
        catch (Exception e)
        {
            return Guid.Empty;
        }
    }

    protected BaseRequest MapFromSession()
    {
        return new BaseRequest
        {
            RequestorId = _userSessionService.GetLogInIdentity(),
            RequestorEmail = _userSessionService.GetEmail(),
        };
    }
    
    protected Guid GetInviteIdFromRoute() => Route<Guid>("inviteId");

    protected bool UploadFiles { get; set; } = false;
}