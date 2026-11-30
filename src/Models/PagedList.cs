namespace NerdDinner.Models;

public class PagedList<T> : List<T>
{
    public PagedList(IEnumerable<T> items, int pageNumber, int pageSize, int totalCount)
    {
        AddRange(items);
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    public int PageNumber { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int PageCount => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < PageCount;
}
