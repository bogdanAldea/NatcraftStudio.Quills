using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.CampaignEndpoints;

public class ChangeCampaignActivityEndpoint 
    : BaseCampaignEndpointsWithRequest<CampaignActivityRequest, Guid>
{
    public ChangeCampaignActivityEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService) 
        : base(writeService, readService) { }

    protected override void Method()
    {
        Patch("{campaignId}/activity");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(CampaignActivityRequest req, CancellationToken ct)
    {
        var campaignId = GetCampaignIdFromRoute();

        var result = await _writeService.ChangeCampaignActivityAsync(campaignId, req, ct);
        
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