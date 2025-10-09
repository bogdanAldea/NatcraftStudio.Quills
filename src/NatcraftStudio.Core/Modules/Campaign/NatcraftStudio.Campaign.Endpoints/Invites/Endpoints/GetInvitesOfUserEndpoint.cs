using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Campaign.Application.Contracts.Invites.Responses;
using NatcraftStudio.Campaign.Application.Features.Invites.GetInvitesOfUser;
using NatcraftStudio.Campaign.Endpoints.Invites.Groups;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Campaign.Endpoints.Invites.Endpoints;

public class GetInvitesOfUserEndpoint : EndpointWithoutRequest<Results<Ok<IReadOnlyCollection<InviteResponse>>, BadRequest<Error>>>
{
    private readonly IMediator _mediator;

    public GetInvitesOfUserEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    public override void Configure()
    {
        Patch("my-invites");
        Group<InviteGroup>();
    }

    public override async Task<Results<Ok<IReadOnlyCollection<InviteResponse>>, BadRequest<Error>>> ExecuteAsync(CancellationToken ct)
    {
        var command = new GetInvitesOfUserQuery();
        var result = await _mediator.Send(command, ct);
        
        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }

        return TypedResults.BadRequest(result.Error);
    }
}