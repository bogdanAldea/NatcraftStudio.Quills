using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Campaign.Application.Contracts.Invites.Requests;
using NatcraftStudio.Campaign.Application.Features.Invites.SendInviteForCampaign;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Endpoints.Invites.Groups;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Campaign.Endpoints.Invites.Endpoints;

public class SendInviteForCampaignEndpoint : Endpoint<InviteSentRequest, Results<Ok<Guid>, BadRequest<Error>>>
{
    private readonly IMediator _mediator;

    public SendInviteForCampaignEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("send-invite");
        Group<InviteGroup>();
    }

    public override async Task<Results<Ok<Guid>, BadRequest<Error>>> ExecuteAsync(InviteSentRequest req, CancellationToken ct)
    {
        var command = new SendInviteForCampaignCommand
        {
            CampaignId = new CampaignId(req.CampaignId),
            InvitedPersonEmail = req.InvitedPersonEmail,
        };
        
        var result = await _mediator.Send(command, ct);

        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }

        return TypedResults.BadRequest(result.Error);
    }
}