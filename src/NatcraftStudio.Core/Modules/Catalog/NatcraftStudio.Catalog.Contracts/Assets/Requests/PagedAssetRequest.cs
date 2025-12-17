using FastEndpoints;

namespace NatcraftStudio.Catalog.Contracts.Assets.Requests;

public record PagedAssetRequest
{
    [QueryParam] 
    public Guid LibraryId { get; set; }
    
    [QueryParam]
    public int AssetCode { get; set; }
    
    [QueryParam]
    public int PageSize { get; set; } = 6;

    [QueryParam]
    public int CurrentPage { get; set; } = 1;
}