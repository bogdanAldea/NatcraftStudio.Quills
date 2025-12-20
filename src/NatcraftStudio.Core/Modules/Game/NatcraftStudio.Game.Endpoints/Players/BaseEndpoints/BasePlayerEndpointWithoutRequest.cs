using FastEndpoints;
using NatcraftStudio.Game.Contracts.Players.Services;

namespace NatcraftStudio.Game.Endpoints.Players.BaseEndpoints;

public abstract class BasePlayerEndpointWithoutRequest<TResponse>
    : BasePlayerEndpoint<EmptyRequest, TResponse>
{
    protected BasePlayerEndpointWithoutRequest(
        IPlayerReadService readService,
        IPlayerWriteService writeService
        ) : base(readService, writeService)
    {
    }
}