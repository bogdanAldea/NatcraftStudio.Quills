using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.CampaignEndpoints;

public class ChangeCampaignActivityEndpoint 
    : BaseCampaignEndpointsWithRequest<CampaignActivityChangeRequest, Guid>
{
    public ChangeCampaignActivityEndpoint(ICampaignService service) : base(service)
    {
    }

    protected override void Method()
    {
        Patch("{campaignId}/activity");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(CampaignActivityChangeRequest req, CancellationToken ct)
    {
        var campaignId = GetCampaignIdFromRoute();

        var result = await _service.ChangeCampaignActivityAsync(campaignId, req.Activity, ct);
        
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