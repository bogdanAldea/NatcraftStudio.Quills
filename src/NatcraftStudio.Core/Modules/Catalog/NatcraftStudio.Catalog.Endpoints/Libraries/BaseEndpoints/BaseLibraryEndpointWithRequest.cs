using NatcraftStudio.Catalog.Contracts.Libraries.Services;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

public abstract class BaseLibraryEndpointWithRequest<TRequest, TResponse> 
    : BaseLibraryEndpoint<TRequest, TResponse> where TRequest : notnull
{
    protected BaseLibraryEndpointWithRequest(ILibraryService service) 
        : base(service) { }
}