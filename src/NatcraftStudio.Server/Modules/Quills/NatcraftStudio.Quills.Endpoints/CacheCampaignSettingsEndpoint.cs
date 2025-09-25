using MediatR;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignSettings;

namespace NatcraftStudio.Quills.Endpoints;

public class CacheCampaignSettingsEndpoint : BaseQuillsEndpointWithRequest<CacheCampaignSettingsCommand, CampaignCacheResponse>
{
    public CacheCampaignSettingsEndpoint(IMediator mediator) : base(mediator)
    {
    }

    protected override string Route => "cache-settings";

    protected override void Method(string route) => Post(route);

    public override async Task HandleAsync(CacheCampaignSettingsCommand req, CancellationToken ct)
    {
        var result = await _mediator.Send(req, ct);
        
        if (result is { IsSuccess: true, Payload.Value: not null })
        {
            await Send.OkAsync(result.Payload.Value, ct);
        }

        else
        {
            await Send.ErrorsAsync(4000, ct);
        }
    }
}