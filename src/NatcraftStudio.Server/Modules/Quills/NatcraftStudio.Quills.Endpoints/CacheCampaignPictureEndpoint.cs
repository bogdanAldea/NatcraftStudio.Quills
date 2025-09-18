using MediatR;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;

namespace NatcraftStudio.Quills.Endpoints;

public class CacheCampaignPictureEndpoint
    : BaseQuillsEndpointWithRequest<CacheCampaignPictureEndpoint, CampaignCacheResponse>
{
    public CacheCampaignPictureEndpoint(IMediator mediator) : base(mediator)
    {
    }

    protected override string Route => "cache-picture";
    
    protected override void Method(string route) => Post(route);

    public override async Task HandleAsync(
        CacheCampaignPictureEndpoint request,
        CancellationToken ct)
    {
        
    }
}