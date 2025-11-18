using FastEndpoints;

namespace NatcraftStudio.Catalog.Contracts.Libraries.Requests;

public record PagedLibraryRequest
{
    [QueryParam]
    public Guid CampaignId { get; init; }
    [QueryParam]
    public bool WithPageSize { get; set; }
    [QueryParam]
    public int PageSize { get; set; }
    [QueryParam]
    public bool WithCurrentPage { get; set; }
    [QueryParam]
    public int CurrentPage { get; set; }
}