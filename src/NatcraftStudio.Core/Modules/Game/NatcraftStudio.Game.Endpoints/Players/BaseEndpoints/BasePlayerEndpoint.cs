using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Players.Services;
using NatcraftStudio.Game.Endpoints.Players.Groups;

namespace NatcraftStudio.Game.Endpoints.Players.BaseEndpoints;

public abstract class BasePlayerEndpoint<TRequest, TResponse>
    : Endpoint<TRequest, Results<Ok<TResponse>, ProblemHttpResult>> where TRequest : notnull
{
    protected readonly IPlayerService _service;

    protected BasePlayerEndpoint(IPlayerService service)
    {
        _service = service;
    }
    
    public override void Configure()
    {
        Method();
        Group<PlayerGroup>();
    }
    
    protected abstract void Method();
}