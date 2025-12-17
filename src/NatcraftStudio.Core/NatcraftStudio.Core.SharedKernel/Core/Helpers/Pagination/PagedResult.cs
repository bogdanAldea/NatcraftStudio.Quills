namespace NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

public record PagedResult<T>
{
    public int TotalResultCount { get; set; }

    public int TotalPagesCount => TotalResultCount / PageSize + (TotalResultCount % PageSize > 0 ? 1 : 0);

    public int PageSize { get; set; } = 1000;

    public int CurrentPage { get; set; }

    public IReadOnlyCollection<T> Results { get; set; } = new List<T>();
}