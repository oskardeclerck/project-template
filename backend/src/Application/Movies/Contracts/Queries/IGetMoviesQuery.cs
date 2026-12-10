using Application.Movies.Contracts.Data;
using Application.Movies.Contracts.Filters;
using Application.Shared.Pagination;

namespace Application.Movies.Contracts.Queries;

public interface IGetMoviesQuery
{
    Task<PagedResult<MovieData>> FetchPage(
        GetMoviesFilter filter,
        Pagination pagination
    );
}
