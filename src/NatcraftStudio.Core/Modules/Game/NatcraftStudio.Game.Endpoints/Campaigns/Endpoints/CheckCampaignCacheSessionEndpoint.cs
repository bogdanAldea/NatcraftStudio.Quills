using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class CheckCampaignCacheSessionEndpoint : EndpointWithoutRequest<Results<Ok<Payload<CampaignCacheResponse?>>, ProblemHttpResult>>
{
    private readonly ICampaignService _campaignService;
    
    public CheckCampaignCacheSessionEndpoint(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }
    
    public override void Configure()
    {
        Get("check-session");
        Group<CampaignGroup>();
    }

    public override async Task<Results<Ok<Payload<CampaignCacheResponse?>>, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var result = await _campaignService.CheckCampaignCacheSessionAsync();
        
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