using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Contracts.Invites.Requests;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class SendInviteForCampaignEndpoint : Endpoint<SendInviteRequest, Results<Ok<Guid>, BadRequest<string>>>
{
    private readonly ICampaignService _service;

    public SendInviteForCampaignEndpoint(ICampaignService service)
    {
        _service = service;
    }

    public override void Configure()
    {
        Post("send-invite");
        Group<CampaignGroup>();
    }

    public override async Task<Results<Ok<Guid>, BadRequest<string>>> ExecuteAsync(SendInviteRequest req, CancellationToken ct)
    {
        var campaignId = Route<Guid>("campaignId");
        
        var result = await _service.SendInviteAsync(campaignId, req, ct);

        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }

        return TypedResults.BadRequest(result.Error.Message);
    }
}