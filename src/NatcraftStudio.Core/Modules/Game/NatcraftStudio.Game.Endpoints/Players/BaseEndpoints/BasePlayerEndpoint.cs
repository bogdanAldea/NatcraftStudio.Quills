using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Players.Services;
using NatcraftStudio.Game.Endpoints.Players.Groups;

namespace NatcraftStudio.Game.Endpoints.Players.BaseEndpoints;

public abstract class BasePlayerEndpoint<TRequest, TResponse>
    : Endpoint<TRequest, Results<Ok<TResponse>, ProblemHttpResult>> where TRequest : notnull
{
    protected readonly IPlayerReadService _readService;
    protected readonly IPlayerWriteService _writeService;

    protected BasePlayerEndpoint(
        IPlayerReadService readService, 
        IPlayerWriteService writeService)
    {
        _readService = readService;
        _writeService = writeService;
    }
    
    public override void Configure()
    {
        Method();
        Group<PlayerGroup>();
    }
    
    protected abstract void Method();
}