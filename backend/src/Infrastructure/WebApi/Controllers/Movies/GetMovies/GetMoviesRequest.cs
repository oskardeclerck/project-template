using System.ComponentModel.DataAnnotations;
using Application.Shared.Pagination;

namespace Infrastructure.WebApi.Controllers.Movies.GetMovies;

public sealed record GetMoviesRequest
{
    public string? Search { get; init; }

    [Range(Pagination.MinPageNumber, int.MaxValue, ErrorMessage = "{0} must be at least {1}.")]
    public int? PageNumber { get; init; }

    [Range(Pagination.MinPageSize, Pagination.MaxPageSize, ErrorMessage = "{0} must be between {1} and {2}.")]
    public int? PageSize { get; init; }
}
