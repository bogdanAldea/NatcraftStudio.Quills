using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class CheckCampaignCacheSessionEndpoint
    : BaseCampaignEndpointWithoutRequest<Payload<CampaignCacheResponse?>>
{
    public CheckCampaignCacheSessionEndpoint(ICampaignService service) : base(service)
    {
    }
    
    protected override void Method()
    {
        Get("check-session");
    }

    public override async Task<Results<Ok<Payload<CampaignCacheResponse?>>, ProblemHttpResult>> ExecuteAsync(EmptyRequest req, CancellationToken ct)
    {
        var result = await _service.CheckCampaignCacheSessionAsync();
        
        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload);
        }
        
        var problem = TypedResults.Problem(
            statusCode: StatusCodes.Status400BadRequest, 
            detail: result.Error.Message);

        return problem;
    }
}