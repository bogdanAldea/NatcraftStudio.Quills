using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using NatcraftStudio.Campaign.Application.Contracts.Invites.Requests;
using NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.AcceptInviteForCampaign;
using NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.BaseInviteStatusChange;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Endpoints.Invites.Groups;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Campaign.Endpoints.Invites.Endpoints;

public class AcceptInviteForCampaignEndpoint : Endpoint<InviteStatusChangeRequest, Results<Ok<Guid>, BadRequest<Error>>>
{
    private readonly IMediator _mediator;

    public AcceptInviteForCampaignEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    public override void Configure()
    {
        Patch("accept-invite");
        Group<InviteGroup>();
    }

    public override async Task<Results<Ok<Guid>, BadRequest<Error>>> ExecuteAsync(InviteStatusChangeRequest req, CancellationToken ct)
    {
        var command = new AcceptInviteForCampaignCommand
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