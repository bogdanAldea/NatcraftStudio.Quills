using NatcraftStudio.Catalog.Contracts.Assets.Services;
using NatcraftStudio.Catalog.Endpoints.Assets.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

public abstract class BaseAssetEndpointWithRequest<TRequest, TResponse> 
    : BaseAssetEndpoint<TRequest, TResponse> where TRequest : notnull
{
    protected BaseAssetEndpointWithRequest(
        IAssetWriteService writeService,
        IAssetReadService readService) 
        : base(writeService, readService)
    {
    }
}