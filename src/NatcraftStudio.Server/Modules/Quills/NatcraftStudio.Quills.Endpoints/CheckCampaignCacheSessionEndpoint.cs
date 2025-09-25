using MediatR;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CheckCampaignCacheSession;

namespace NatcraftStudio.Quills.Endpoints;

public class CheckCampaignCacheSessionEndpoint : BaseQuillsEndpointWithoutRequest<CampaignCacheResponse>
{
    public CheckCampaignCacheSessionEndpoint(IMediator mediator) : base(mediator)
    {
    }

    protected override string Route => "campaigns/check-cache-session";
    protected override void Method(string route) => Get(route);

    public override async Task HandleAsync(CancellationToken ct)
    {
        var query = new CheckCampaignCacheSessionQuery();
        var result = await _mediator.Send(query, ct);
        
        if (result.IsSuccess)
            await Send.OkAsync(result.Payload.Value, ct);

        else
            await Send.NotFoundAsync(ct);
    }
}