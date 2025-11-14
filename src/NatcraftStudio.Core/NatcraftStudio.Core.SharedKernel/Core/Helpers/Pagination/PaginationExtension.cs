namespace NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

public static class PaginationExtensions
{
    public static IQueryable<T> Paginate<T>(
        this IQueryable<T> query, 
        PagedRequest request)
    {
        return query.Skip((request.CurrentPage - 1) * request.PageSize).Take(request.PageSize);
    }

    public static IQueryable<T> Paginate<T>(
        this IQueryable<T> query,
        bool withPage,
        bool withPageSize,
        int page,
        int pageSize)
    {
        if (!withPageSize || pageSize <= 0)
            return query;
        
        if (!withPage)
            return query.Take(pageSize);
        
        var current = page <= 0 ? 1 : page;
        return query
            .Skip((current - 1) * pageSize)
            .Take(pageSize);
    }
}