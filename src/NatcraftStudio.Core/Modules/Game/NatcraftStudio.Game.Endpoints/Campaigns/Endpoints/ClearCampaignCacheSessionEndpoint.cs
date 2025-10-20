using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class ClearCampaignCacheSessionEndpoint
    : BaseCampaignEndpointWithoutRequest<bool>
{
    public ClearCampaignCacheSessionEndpoint(ICampaignService service) : base(service)
    {
    }
    
    protected override void Method()
    {
        Delete("clear-session");
    }

    public override async Task<Results<Ok<bool>, ProblemHttpResult>> ExecuteAsync(EmptyRequest req, CancellationToken ct)
    {
        var result = await _service.ClearCampaignCacheSessionAsync();
        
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