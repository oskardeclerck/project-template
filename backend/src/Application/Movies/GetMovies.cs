using Application.Movies.Contracts.Data;
using Application.Movies.Contracts.Filters;
using Application.Movies.Contracts.Queries;
using Application.Shared.Pagination;
using Domaincrafters.Application;

namespace Application.Movies;

public sealed record GetMoviesInput(
    string? Search,
    int? PageNumber,
    int? PageSize
);

public sealed class GetMovies(
    IGetMoviesQuery getMoviesQuery
) : IUseCase<GetMoviesInput, Task<PagedResult<MovieData>>>
{
    public async Task<PagedResult<MovieData>> Execute(GetMoviesInput input)
    {
        GetMoviesFilter filter = new(input.Search);
        Pagination pagination = new(input.PageNumber, input.PageSize);
        
        return await getMoviesQuery.FetchPage(
            filter,
            pagination
        );
    }
}
