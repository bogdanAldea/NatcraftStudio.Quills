using FastEndpoints;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.ReadService;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.WriteService;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

public abstract class BaseLibraryEndpointWithoutRequest<TResponse>
    : BaseLibraryEndpoint<EmptyRequest, TResponse>
{
    protected BaseLibraryEndpointWithoutRequest(
        ILibraryWriteService writeService,
        ILibraryReadService readService) 
        : base(writeService, readService)
    {
    }
}