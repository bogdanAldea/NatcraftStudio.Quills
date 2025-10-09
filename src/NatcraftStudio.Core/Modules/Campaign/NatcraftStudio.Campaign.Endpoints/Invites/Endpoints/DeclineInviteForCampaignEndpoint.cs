using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Campaign.Application.Contracts.Invites.Requests;
using NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.DeclineInviteForCampaign;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Endpoints.Invites.Groups;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Campaign.Endpoints.Invites.Endpoints;

public class DeclineInviteForCampaignEndpoint :  Endpoint<InviteStatusChangeRequest, Results<Ok<Guid>, BadRequest<Error>>>
{
    private readonly IMediator _mediator;

    public DeclineInviteForCampaignEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    public override void Configure()
    {
        Patch("decline-invite");
        Group<InviteGroup>();
    }
    
    public override async Task<Results<Ok<Guid>, BadRequest<Error>>> ExecuteAsync(InviteStatusChangeRequest req, CancellationToken ct)
    {
        var command = new DeclineInviteForCampaignCommand()
        {
            CampaignId = new CampaignId(req.CampaignId),
            InviteId = new InviteId(req.InviteId),
        };
        
        var result = await _mediator.Send(command, ct);

        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }

        return TypedResults.BadRequest(result.Error);
    }
}