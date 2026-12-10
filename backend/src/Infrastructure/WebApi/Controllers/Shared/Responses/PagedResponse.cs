namespace Infrastructure.WebApi.Controllers.Shared.Responses;

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Data,
    PaginationResponse Pagination
);
