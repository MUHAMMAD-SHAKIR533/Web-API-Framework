namespace WebApiFramework.Query;

public sealed class QueryOptions
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string SortBy { get; init; } = "id";
    public bool Descending { get; init; }
}

public sealed class PagedResult<T>
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalRecords { get; init; }
    public int TotalPages { get; init; }
    public IReadOnlyList<T> Data { get; init; } = [];
}
