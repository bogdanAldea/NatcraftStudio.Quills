using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.InviteEndpoints;

public class GetInviteRequirementsEndpoint
    : BaseCampaignEndpointWithoutRequest<InviteRequirementResponse>
{
    public GetInviteRequirementsEndpoint(ICampaignService service) : base(service)
    {
    }

    protected override void Method()
    {
        Get("{campaignId?}/invites/requirements");
    }

    public override async Task<Results<Ok<InviteRequirementResponse>, ProblemHttpResult>> ExecuteAsync(
        EmptyRequest req, 
        CancellationToken ct)
    {
        var campaignId = GetCampaignIdFromRoute();
        
        var result = await _service.GetInviteRequirementsAsync(campaignId, ct);
        
        if (result.IsSuccess)
            return TypedResults.Ok(result.Payload.Value);
        
        var problem = TypedResults.Problem(
            statusCode: StatusCodes.Status400BadRequest, 
            detail: result.Error.Message);

        return problem;
    }
}