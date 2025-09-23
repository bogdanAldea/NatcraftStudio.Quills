using MediatR;
using NatcraftStudio.Quills.Application.Features.Campaigns.Cache_StartCampaignCacheSession;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;

namespace NatcraftStudio.Quills.Endpoints;

public class StartCampaignCacheSession : BaseQuillsEndpointWithoutRequest<CampaignCacheResponse>
{
    public StartCampaignCacheSession(IMediator mediator) : base(mediator)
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