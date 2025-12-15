using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Players.Responses;
using NatcraftStudio.Game.Contracts.Players.Services;
using NatcraftStudio.Game.Endpoints.Players.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Players.Endpoints;

public class GetPlayerProfilesForUserEndpoint
    : BasePlayerEndpointWithoutRequest<IReadOnlyCollection<PlayerResponse>>
{
    public GetPlayerProfilesForUserEndpoint(
        IPlayerReadService readService,
        IPlayerWriteService writeService) 
        : base(readService, writeService)
    {
    }

    protected override void Method()
    {
        Get("");
    }

    public override async Task<Results<Ok<IReadOnlyCollection<PlayerResponse>>, ProblemHttpResult>> ExecuteAsync(
        EmptyRequest req, 
        CancellationToken ct)
    {
        var result = await _readService.GetPlayerProfilesForUserAsync(ct);
        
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