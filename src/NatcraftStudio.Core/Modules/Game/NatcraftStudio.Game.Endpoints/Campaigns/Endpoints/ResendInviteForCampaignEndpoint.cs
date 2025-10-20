using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Contracts.Invites.Requests;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class ResendInviteForCampaignEndpoint : EndpointWithoutRequest<Results<Ok<Guid>, BadRequest<string>>>
{
    private readonly ICampaignService _service;

    public ResendInviteForCampaignEndpoint(ICampaignService service)
    {
        _service = service;
    }

    public override void Configure()
    {
        Patch("invites/{inviteId}/resend");
        Group<CampaignGroup>();
    }
    
    public override async Task<Results<Ok<Guid>, BadRequest<string>>> ExecuteAsync(CancellationToken ct)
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

        return TypedResults.BadRequest(result.Error.Message);
    }
}