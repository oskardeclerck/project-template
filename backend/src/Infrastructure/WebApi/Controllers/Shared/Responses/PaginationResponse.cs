namespace Infrastructure.WebApi.Controllers.Shared.Responses;

public sealed record PaginationResponse(
    int PageNumber,
    int PageSize,
    int TotalRecords,
    int TotalPages
);
