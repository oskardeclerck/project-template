using Application.Movies.Contracts.Data;
using Application.Movies.Contracts.Filters;
using Application.Movies.Contracts.Queries;
using Application.Shared.Pagination;
using Infrastructure.Persistence.EntityFramework.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.Queries.Movies;

public sealed class GetMoviesQuery(QueryContextBase queryContext) : IGetMoviesQuery
{
    public async Task<PagedResult<MovieData>> FetchPage(
        GetMoviesFilter filter,
        Pagination pagination
    )
    {
        IQueryable<MovieData> movies = queryContext.Movies;

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string search = filter.Search.Trim().ToLowerInvariant();
            movies = movies.Where(movie => movie.Title.ToLower().Contains(search));
        }

        int totalRecords = await movies.CountAsync();

        if (pagination.Offset >= totalRecords)
        {
            return new PagedResult<MovieData>(pagination, totalRecords, []);
        }

        List<MovieData> items = await movies
            .OrderBy(movie => movie.Title)
            .ThenBy(movie => movie.Id)
            .Skip(pagination.Offset)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResult<MovieData>(pagination, totalRecords, items);
    }
}
