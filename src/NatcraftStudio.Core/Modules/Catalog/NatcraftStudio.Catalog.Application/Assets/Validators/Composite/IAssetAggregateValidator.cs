using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Domain.__Common;

namespace NatcraftStudio.Catalog.Application.Assets.Validators.Composite;

public interface IAssetAggregateValidator
{
    Task ValidateAssetId(AssetId assetId);
    Task ValidateAssetRequest(AssetRequest request);
}