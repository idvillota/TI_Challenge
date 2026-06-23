namespace JobTracker.Shared.Pagination;

public sealed class PagedList<T>
{
    public PagedList(IReadOnlyList<T> items, int totalCount, int page, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }

    public IReadOnlyList<T> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int PageSize { get; }
    public bool HasNextPage => Page * PageSize < TotalCount;
}
