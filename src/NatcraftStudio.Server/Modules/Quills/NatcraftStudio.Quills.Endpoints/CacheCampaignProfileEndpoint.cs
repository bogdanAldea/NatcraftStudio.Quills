using MediatR;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignProfile;

namespace NatcraftStudio.Quills.Endpoints;

public class CacheCampaignProfileEndpoint : BaseQuillsEndpointWithRequest<CacheCampaignProfileCommand, CampaignCacheResponse>
{
    public CacheCampaignProfileEndpoint(IMediator mediator) : base(mediator)
    {
    }

    protected override string Route => "cache-profile";

    protected override void Method(string route) => Post(route);

    public override async Task HandleAsync(
        CacheCampaignProfileCommand request,
        CancellationToken ct)
    {
        var result = await _mediator.Send(request, ct);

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