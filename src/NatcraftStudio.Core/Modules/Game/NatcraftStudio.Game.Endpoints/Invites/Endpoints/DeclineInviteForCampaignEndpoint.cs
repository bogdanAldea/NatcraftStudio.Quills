using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Invites.Requests;
using NatcraftStudio.Game.Contracts.Invites.Services;
using NatcraftStudio.Game.Endpoints.Invites.Groups;

namespace NatcraftStudio.Game.Endpoints.Invites.Endpoints;

public class DeclineInviteForCampaignEndpoint :  Endpoint<InviteStatusChangeRequest, Results<Ok<Guid>, BadRequest<string>>>
{
    private readonly IInvitesService _service;

    public DeclineInviteForCampaignEndpoint(IInvitesService service)
    {
        _service = service;
    }

    public override void Configure()
    {
        Patch("decline-invite");
        Group<InviteGroup>();
    }
    
    public override async Task<Results<Ok<Guid>, BadRequest<string>>> ExecuteAsync(InviteStatusChangeRequest req, CancellationToken ct)
    {
        
        var result = await _service.DeclineInviteAsync(req, ct);

        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }

        return TypedResults.BadRequest(result.Error.Message);
    }
}