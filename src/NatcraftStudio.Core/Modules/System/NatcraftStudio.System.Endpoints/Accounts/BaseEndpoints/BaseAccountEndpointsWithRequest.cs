using NatcraftStudio.System.Contracts.Accounts.Services;

namespace NatcraftStudio.System.Endpoints.Accounts.BaseEndpoints;

public abstract class BaseAccountEndpointsWithRequest<TRequest, TResponse> 
    : BaseAccountEndpoint<TRequest, TResponse> where TRequest : notnull
{
    protected BaseAccountEndpointsWithRequest(IAccountService service) 
        : base(service) { }
}