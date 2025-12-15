using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.CampaignEndpoints;

public class SoftDeleteCampaignEndpoint
    : BaseCampaignEndpointWithoutRequest<bool>
{
    public SoftDeleteCampaignEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService) 
        : base(writeService, readService) { }

    protected override void Method()
    {
        Patch("{campaignId}/delete");
    }

    public override async Task<Results<Ok<bool>, ProblemHttpResult>> ExecuteAsync(EmptyRequest req, CancellationToken ct)
    {
        var campaignId = GetCampaignIdFromRoute();

        var result = await _writeService.DeleteCampaignAsync(campaignId, ct);
        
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