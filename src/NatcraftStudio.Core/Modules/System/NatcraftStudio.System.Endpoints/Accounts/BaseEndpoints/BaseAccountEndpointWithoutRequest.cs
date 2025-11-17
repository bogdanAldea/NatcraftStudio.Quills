using FastEndpoints;
using NatcraftStudio.System.Contracts.Accounts.Services;

namespace NatcraftStudio.System.Endpoints.Accounts.BaseEndpoints;

public abstract class BaseAccountEndpointWithoutRequest<TResponse>
    : BaseAccountEndpoint<EmptyRequest, TResponse>
{
    protected BaseAccountEndpointWithoutRequest(IAccountService service) 
        : base(service) { }
}