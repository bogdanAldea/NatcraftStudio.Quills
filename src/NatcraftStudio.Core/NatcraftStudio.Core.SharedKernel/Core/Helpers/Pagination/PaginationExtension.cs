namespace NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

public static class PaginationExtensions
{
    public static IQueryable<T> Paginate<T>(this IQueryable<T> query, PagedRequest request)
    {
        return query.Skip((request.CurrentPage - 1) * request.PageSize).Take(request.PageSize);
    }
}