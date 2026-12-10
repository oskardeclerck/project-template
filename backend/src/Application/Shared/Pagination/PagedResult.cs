namespace Application.Shared.Pagination;

public sealed record PagedResult<T>(
    Pagination Pagination,
    int TotalRecords,
    IReadOnlyList<T> Items
)
{
    public int TotalPages => (int)Math.Ceiling((double) TotalRecords / Pagination.PageSize);
}
