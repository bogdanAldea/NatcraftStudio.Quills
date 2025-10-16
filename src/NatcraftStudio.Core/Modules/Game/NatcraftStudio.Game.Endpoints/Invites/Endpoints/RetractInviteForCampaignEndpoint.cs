using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Invites.Requests;
using NatcraftStudio.Game.Contracts.Invites.Services;
using NatcraftStudio.Game.Endpoints.Invites.Groups;
using ProblemDetails = Microsoft.AspNetCore.Mvc.ProblemDetails;

namespace NatcraftStudio.Game.Endpoints.Invites.Endpoints;

public class RetractInviteForCampaignEndpoint : Endpoint<InviteStatusChangeRequest, Results<Ok<Guid>, ProblemHttpResult>>
{
    private readonly IInvitesService _service;

    public RetractInviteForCampaignEndpoint(IInvitesService service)
    {
        _service = service;
    }
    
    public override void Configure()
    {
        Patch("retract-invite");
        Group<InviteGroup>();
    }
    
    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(InviteStatusChangeRequest req, CancellationToken ct)
    {
        var result = await _service.RetractInviteAsync(req, ct);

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