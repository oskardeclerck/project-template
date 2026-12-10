using Aornis;
using Application.Movies.Contracts.Data;
using Application.Movies.Contracts.Queries;
using Infrastructure.Persistence.EntityFramework.Contexts;

namespace Infrastructure.Persistence.EntityFramework.Queries.Movies;

public sealed class GetMovieByIdQuery(QueryContextBase queryContextBase) : IGetMovieByIdQuery
{
    public async Task<Optional<MovieData>> ById(string id)
    {
        MovieData? movie = await queryContextBase.Movies.FindAsync(id);

        return movie != null
            ? Optional.Of(movie)
            : Optional<MovieData>.Empty;
    }
}