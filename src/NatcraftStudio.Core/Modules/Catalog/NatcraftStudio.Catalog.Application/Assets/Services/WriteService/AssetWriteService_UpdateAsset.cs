using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Assets.Services.WriteService;

public partial class AssetWriteService
{
    public async Task<Result<Guid>> UpdateAssetAsync(Guid assetId, AssetRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}