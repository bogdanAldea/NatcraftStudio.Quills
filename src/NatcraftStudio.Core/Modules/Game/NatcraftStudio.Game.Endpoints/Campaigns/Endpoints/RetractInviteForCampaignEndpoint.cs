using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Contracts.Invites.Requests;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;
using ProblemDetails = Microsoft.AspNetCore.Mvc.ProblemDetails;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class RetractInviteForCampaignEndpoint : EndpointWithoutRequest<Results<Ok<Guid>, ProblemHttpResult>>
{
    private readonly ICampaignService _service;

    public RetractInviteForCampaignEndpoint(ICampaignService service)
    {
        _service = service;
    }
    
    public override void Configure()
    {
        Patch("invites/{inviteId}/retract");
        Group<CampaignGroup>();
    }
    
    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(CancellationToken ct)
    {
        var campaignId = Route<Guid>("campaignId");
        var inviteId = Route<Guid>("inviteId");

        var request = new InviteStatusChangeRequest
        {
            CampaignId = campaignId,
            InviteId = inviteId
        };
        
        var result = await _service.RetractInviteAsync(request, ct);

        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }

        var problem = TypedResults.Problem(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "",
            Detail = result.Error.Message,
        });

        return problem;
    }
}