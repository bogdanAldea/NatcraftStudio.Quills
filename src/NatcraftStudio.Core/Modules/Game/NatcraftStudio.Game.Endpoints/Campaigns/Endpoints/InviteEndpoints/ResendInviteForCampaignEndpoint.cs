using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class ResendInviteForCampaignEndpoint 
    : BaseCampaignEndpointWithoutRequest<Guid>
{
    public ResendInviteForCampaignEndpoint(ICampaignService service) : base(service)
    {
    }

    protected override void Method()
    {
        Patch("{campaignId}/invites/{inviteId}/resend");
    }
    
    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(EmptyRequest req, CancellationToken ct)
    {
        var campaignId = Route<Guid>("campaignId");
        var inviteId = Route<Guid>("inviteId");

        var request = new InviteStatusChangeRequest
        {
            CampaignId = campaignId,
            InviteId = inviteId
        };
        
        var result = await _service.ResendInviteAsync(request, ct);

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