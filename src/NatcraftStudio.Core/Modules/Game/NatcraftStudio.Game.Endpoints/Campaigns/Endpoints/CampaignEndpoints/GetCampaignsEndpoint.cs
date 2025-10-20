using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class GetCampaignsEndpoint 
    : BaseCampaignEndpointsWithRequest<PagedGetCampaignRequest, PagedCampaignResponse> 
{
    public GetCampaignsEndpoint(ICampaignService service) : base(service)
    {
    }
    
    protected override void Method()
    {
        Get("");
    }

    public override async Task<Results<Ok<PagedCampaignResponse>, ProblemHttpResult>> ExecuteAsync(
        PagedGetCampaignRequest req, 
        CancellationToken ct)
    {
        var result = await _service.GetCampaignsForUserAsync(req, ct);

        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }
        
        var problem = TypedResults.Problem(
            statusCode: StatusCodes.Status400BadRequest, 
            detail: result.Error.Message);

        return problem;
    }
}