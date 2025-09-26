namespace NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

public record PagedRequest
{
    public int PageSize { get; set; } = 6;

    public int CurrentPage { get; set; } = 1;
}