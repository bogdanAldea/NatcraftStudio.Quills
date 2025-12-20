using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Catalog.Contracts.Assets.Responses.Asset;

public record PagedAssetResponse : PagedResult<AssetResponse>;