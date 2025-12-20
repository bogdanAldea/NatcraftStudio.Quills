using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.InviteEndpoints;

public class GetInviteRequirementsEndpoint
    : BaseCampaignEndpointWithoutRequest<InviteRequirementResponse>
{
    public GetInviteRequirementsEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService, 
        IUserSessionService userSessionService) 
        : base(writeService, readService, userSessionService)  { }

    protected override void Method()
    {
        Get("{campaignId?}/invites/requirements");
    }

    public override async Task<Results<Ok<InviteRequirementResponse>, ProblemHttpResult>> ExecuteAsync(
        EmptyRequest req, 
        CancellationToken ct)
    {
        var campaignId = GetCampaignIdFromRoute();
        
        var result = await _readService.GetInviteRequirementsAsync(campaignId, ct);
        
        if (result.IsSuccess)
            return TypedResults.Ok(result.Payload.Value);
        
        var problem = TypedResults.Problem(
            statusCode: StatusCodes.Status400BadRequest, 
            detail: result.Error.Message);

        return problem;
    }
}