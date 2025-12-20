using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.InviteEndpoints;

public class DeclineInviteForCampaignEndpoint 
    : BaseCampaignEndpointWithoutRequest<Guid>
{
    public DeclineInviteForCampaignEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService, 
        IUserSessionService userSessionService) 
        : base(writeService, readService, userSessionService)  { }
    
    protected override void Method()
    {
        Patch("{campaignId}/invites/{inviteId}/decline");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(EmptyRequest req, CancellationToken ct)
    {
        var campaignId = Route<Guid>("campaignId");
        var inviteId = Route<Guid>("inviteId");

        var request = new InviteStatusRequest
        {
            CampaignId = campaignId,
            InviteId = inviteId
        };
        
        var result = await _writeService.DeclineInviteAsync(request, ct);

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