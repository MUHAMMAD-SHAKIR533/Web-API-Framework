namespace WebApiFramework.Query;

public static class QueryableQueryExtensions
{
    public static PagedResult<T> ApplyQuery<T>(
        this IQueryable<T> source,
        QueryOptions options,
        Func<IQueryable<T>, IQueryable<T>>? filter,
        IReadOnlyDictionary<string,
            Func<IQueryable<T>, bool, IOrderedQueryable<T>>> sorters)
    {
        if (options.Page < 1 ||
            options.PageSize < 1 ||
            options.PageSize > 100)
            throw new ArgumentOutOfRangeException(
                nameof(options), "Invalid pagination settings.");

        IQueryable<T> query = source;

        if (filter != null)
            query = filter(query);

        int totalRecords = query.Count();

        if (!sorters.TryGetValue(options.SortBy.ToLowerInvariant(),
            out var sorter))
            throw new ArgumentException("Unsupported sort field.");

        var ordered = sorter(query, options.Descending);

        var data = ordered
            .Skip((options.Page - 1) * options.PageSize)
            .Take(options.PageSize)
            .ToList();

        return new PagedResult<T>
        {
            Page = options.Page,
            PageSize = options.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)options.PageSize),
            Data = data
        };
    }
}
