using FastEndpoints;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

public abstract class BaseLibraryEndpointWithoutRequest<TResponse>
    : BaseLibraryEndpoint<EmptyRequest, TResponse>
{
    protected BaseLibraryEndpointWithoutRequest(ILibraryService service) : base(service)
    {
    }
}