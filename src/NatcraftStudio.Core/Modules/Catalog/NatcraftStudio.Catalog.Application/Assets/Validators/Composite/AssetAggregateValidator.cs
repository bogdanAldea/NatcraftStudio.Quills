using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;

namespace NatcraftStudio.Catalog.Application.Assets.Validators.Composite;

public class AssetAggregateValidator : IAssetAggregateValidator
{
    private readonly BaseValidator<AssetRequest> _assetRequestValidator;
    private readonly BaseValidator<AssetId> _assetIdValidator;

    public AssetAggregateValidator(
        BaseValidator<AssetRequest> assetRequestValidator, 
        BaseValidator<AssetId> assetIdValidator)
    {
        _assetRequestValidator = assetRequestValidator;
        _assetIdValidator = assetIdValidator;
    }

    public async Task ValidateAssetId(AssetId assetId)
        => await _assetIdValidator.ValidateModelAsync(assetId);

    public async Task ValidateAssetRequest(AssetRequest request)
        => await _assetRequestValidator.ValidateModelAsync(request);
}