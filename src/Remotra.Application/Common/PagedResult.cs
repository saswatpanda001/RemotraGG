namespace Remotra.Application.Common;

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int PageSize { get; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;

    public PagedResult(IReadOnlyList<T> items, int totalCount, int page, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }
}

public class ServiceResult
{
    public bool Success { get; protected set; }
    public string? Error { get; protected set; }
    public IEnumerable<string>? Errors { get; protected set; }

    protected ServiceResult() { }

    public static ServiceResult Ok() => new() { Success = true };
    public static ServiceResult Fail(string error) => new() { Success = false, Error = error };
    public static ServiceResult Fail(IEnumerable<string> errors) => new() { Success = false, Errors = errors };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private set; }

    private ServiceResult() { }

    public static ServiceResult<T> Ok(T data) => new() { Success = true, Data = data };
    public static new ServiceResult<T> Fail(string error) => new() { Success = false, Error = error };
    public static new ServiceResult<T> Fail(IEnumerable<string> errors) => new() { Success = false, Errors = errors };
}
