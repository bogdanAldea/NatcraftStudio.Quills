using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Contracts.Assets.Responses;
using NatcraftStudio.Catalog.Contracts.Assets.Responses.Asset;
using NatcraftStudio.Catalog.Contracts.Assets.Responses.Requirements;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Contracts.Assets.Services;

public interface IAssetReadService
{
    Task<Result<AssetRequirementResponse>> GetAssetRequirementsAsync(
        AssetRequirementRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<PagedAssetResponse>> GetAssetsAsync(
        PagedAssetRequest request, 
        CancellationToken cancellationToken);
}