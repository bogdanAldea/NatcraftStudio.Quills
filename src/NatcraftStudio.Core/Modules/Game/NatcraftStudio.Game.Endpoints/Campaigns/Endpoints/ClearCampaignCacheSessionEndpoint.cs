using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class ClearCampaignCacheSessionEndpoint : EndpointWithoutRequest<Results<Ok<bool>, ProblemHttpResult>>
{
    private readonly ICampaignService _campaignService;
    
    public ClearCampaignCacheSessionEndpoint(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }
    
    public override void Configure()
    {
        Delete("clear-session");
        Group<CampaignGroup>();
    }

    public override async Task<Results<Ok<bool>, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var result = await _campaignService.ClearCampaignCacheSessionAsync();
        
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