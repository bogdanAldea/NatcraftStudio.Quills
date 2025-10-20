using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class CacheCampaignProfileEndpoint : Endpoint<CacheCampaignProfileRequest, Results<Ok<CampaignCacheResponse>, ProblemHttpResult>>
{
    private readonly ICampaignService _service;
    
    public CacheCampaignProfileEndpoint(ICampaignService service)
    {
        _service = service;
    }
    
    public override void Configure()
    {
        Patch("cache-profile");
        Group<CampaignGroup>();
    }

    public override async Task<Results<Ok<CampaignCacheResponse>, ProblemHttpResult>> ExecuteAsync(CacheCampaignProfileRequest req, CancellationToken ct)
    {
        var result = await _service.CacheCampaignProfileAsync(req, ct);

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