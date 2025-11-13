using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

public abstract class BaseCampaignEndpoint<TRequest, TResponse>
    : Endpoint<TRequest, Results<Ok<TResponse>, ProblemHttpResult>> where TRequest : notnull
{
    protected readonly ICampaignService _service;

    protected BaseCampaignEndpoint(ICampaignService service)
    {
        _service = service;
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
    
    protected Guid GetInviteIdFromRoute() => Route<Guid>("inviteId");

    protected bool UploadFiles { get; set; } = false;
}