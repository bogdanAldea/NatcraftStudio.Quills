using MediatR;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Features.Campaigns.Cache_StartCampaignCacheSession;

namespace NatcraftStudio.Quills.Endpoints;

public class StartCampaignCacheSessionEndpoint : BaseQuillsEndpointWithoutRequest<CampaignCacheResponse>
{
    public StartCampaignCacheSessionEndpoint(IMediator mediator) : base(mediator)
    {
    }

    protected override string Route => "start-cache-session";
    protected override void Method(string route) => Post(route);

    public override async Task HandleAsync(CancellationToken ct)
    {
        var command = new StartCampaignCacheSessionCommand();
        var result = await _mediator.Send(command, ct);
        
        if (result.IsSuccess)
            await Send.OkAsync(result.Payload.Value, ct);

        else
            await Send.NotFoundAsync(ct);
    }
}