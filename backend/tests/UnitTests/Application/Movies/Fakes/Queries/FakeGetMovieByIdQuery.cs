using Aornis;
using Application.Movies.Contracts.Data;
using Application.Movies.Contracts.Queries;

namespace UnitTests.Application.Movies.Fakes.Queries;

public class FakeGetMovieByIdQuery : IGetMovieByIdQuery
{
    public List<MovieData> Movies { get; } = new();
    
    public Exception? Exception { get; set; }
    
    public Task<Optional<MovieData>> ById(string id)
    {
        if (Exception is not null)
        {
            throw Exception;
        }
        
        MovieData? movie = Movies.FirstOrDefault(md => md.Id == id);
        return Task.FromResult(movie != null ? Optional.Of(movie) : Optional<MovieData>.Empty);
    }
}
