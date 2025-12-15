using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.ReadService;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.WriteService;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

public abstract class BaseLibraryEndpointWithRequest<TRequest, TResponse> 
    : BaseLibraryEndpoint<TRequest, TResponse> where TRequest : notnull
{
    protected BaseLibraryEndpointWithRequest(
        ILibraryWriteService writeService,
        ILibraryReadService readService) 
        : base(writeService, readService) { }
}