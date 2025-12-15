using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Contracts.Assets.Services;

public interface IAssetWriteService
{
    Task<Result<Guid>> CreateAssetAsync(
        AssetRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> UpdateAssetAsync(
        Guid assetId,
        AssetRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> ArchiveAssetAsync(
        Guid assetId,
        CancellationToken cancellationToken);
}