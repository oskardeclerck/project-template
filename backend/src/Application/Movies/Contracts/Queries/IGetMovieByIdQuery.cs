using Aornis;
using Application.Movies.Contracts.Data;

namespace Application.Movies.Contracts.Queries;

public interface IGetMovieByIdQuery
{
    Task<Optional<MovieData>> ById(string id);
}
