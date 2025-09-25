using MediatR;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_GetCampaignsForPlayer;
using NatcraftStudio.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Quills.Endpoints;

public class GetCampaignsForPlayerEndpoint : BaseQuillsEndpointWithRequest<PagedRequest, PagedCampaignDto>
{
    public GetCampaignsForPlayerEndpoint(IMediator mediator) : base(mediator)
    {
    }

    protected override string Route => "";
    
    protected override void Method(string route) => Get(route);

    public override async Task HandleAsync(PagedRequest request, CancellationToken ct)
    {
        var query = new GetCampaignsForPlayerQuery
        {
            PagedRequest = request
        };
        
        var result = await _mediator.Send(query, ct);
        
        if (result.IsSuccess)
            await Send.OkAsync(result.Payload.Value, ct);

        else
            await Send.NotFoundAsync(ct);
    }
}