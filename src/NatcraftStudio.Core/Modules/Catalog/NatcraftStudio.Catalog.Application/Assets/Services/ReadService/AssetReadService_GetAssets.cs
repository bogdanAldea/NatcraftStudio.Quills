using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Contracts.Assets.Responses.Asset;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Assets.Services.ReadService;

public partial class AssetReadService
{
    public async Task<Result<PagedAssetResponse>> GetAssetsAsync(
        PagedAssetRequest request, 
        CancellationToken cancellationToken)
    {
        try
        {
            var assets = _catalogDbContext.Assets
                .Where(asset => asset.AssetCode == (AssetCode)request.AssetCode)
                .Where(asset => asset.LibraryId == new LibraryId(request.LibraryId))
                .OrderBy(asset => asset.Name)
                .Select(asset => _assetAggregateConverter.From(asset, _fileStorageService.GetLocation()));

            var result = new PagedAssetResponse
            {
                CurrentPage = request.CurrentPage,
                PageSize = request.PageSize,
                TotalResultCount = await assets.CountAsync(cancellationToken),
                Results = assets
                    .Paginate(new PagedRequest { PageSize = request.PageSize, CurrentPage = request.CurrentPage })
                    .ToList()
            };
            
            return HandleSuccess(result, "Assets successfully retrieved.");
        }
        catch (Exception e)
        {
            return HandleInternalServerError<PagedAssetResponse>(e.Message);
        }
    }
}