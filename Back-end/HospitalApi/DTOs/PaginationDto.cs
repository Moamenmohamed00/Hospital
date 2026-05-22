namespace HospitalApi.DTOs;

/// <summary>
/// Standard pagination parameters for all list endpoints.
/// Defaults: page 1, 50 items per page, max 200.
/// </summary>
public class PaginationParams
{
    private const int MaxPageSize = 200;
    private int _pageSize = 50;

    public int Page { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }
}

/// <summary>
/// Wrapper for paginated API responses.
/// </summary>
public class PagedResult<T>
{
    public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
