using Application.Movies.Contracts.Data;
using Application.Movies.Contracts.Filters;
using Application.Movies.Contracts.Queries;
using Application.Shared.Pagination;

namespace UnitTests.Application.Movies.Fakes.Queries;

public class FakeGetMoviesQuery : IGetMoviesQuery
{
    public List<MovieData> Movies { get; } = new();
    
    public Exception? Exception { get; set; }
    
    public Task<PagedResult<MovieData>> FetchPage(GetMoviesFilter filter, Pagination pagination)
    {
        if (Exception is not null)
        {
            throw Exception;
        }

        IEnumerable<MovieData> movies = Movies;

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string search = filter.Search.Trim().ToLowerInvariant();
            movies = movies.Where(md => md.Title.ToLower().Contains(search));
        }

        int totalRecords = movies.Count();

        List<MovieData> items = movies
            .OrderBy(movie => movie.Title)
            .ThenBy(movie => movie.Id)
            .Skip(pagination.Offset)
            .Take(pagination.PageSize)
            .ToList();

        return Task.FromResult(new PagedResult<MovieData>(pagination, totalRecords, items));
    }
}
