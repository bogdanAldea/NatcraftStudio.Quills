using FastEndpoints;
using NatcraftStudio.Catalog.Contracts.Assets.Services;
using NatcraftStudio.Catalog.Endpoints.Assets.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

public abstract class BaseAssetEndpointWithoutRequest<TResponse>
    : BaseAssetEndpoint<EmptyRequest, TResponse>
{
    protected BaseAssetEndpointWithoutRequest(
        IAssetWriteService writeService,
        IAssetReadService readService) 
        : base(writeService, readService)
    {
    }
}