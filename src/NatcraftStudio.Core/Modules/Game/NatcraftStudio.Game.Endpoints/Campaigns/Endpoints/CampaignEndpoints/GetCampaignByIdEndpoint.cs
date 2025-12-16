using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.CampaignEndpoints;

public class GetCampaignByIdEndpoint
    : BaseCampaignEndpointWithoutRequest<CampaignResponse>
{
    public GetCampaignByIdEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService, 
        IUserSessionService userSessionService) 
        : base(writeService, readService, userSessionService)  { }

    protected override void Method()
    {
        Get("{campaignId}");
    }

    public override async Task<Results<Ok<CampaignResponse>, ProblemHttpResult>> ExecuteAsync(EmptyRequest req, CancellationToken ct)
    {
        var campaignId = GetCampaignIdFromRoute();
        
        var result = await _readService.GetCampaignByIdAsync(campaignId, ct);
        
        if (result.IsSuccess)
            return TypedResults.Ok(result.Payload.Value);
        
        var problem = TypedResults.Problem(
            statusCode: StatusCodes.Status400BadRequest, 
            detail: result.Error.Message);

        return problem;
    }
}