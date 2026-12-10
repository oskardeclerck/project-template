using Aornis;
using Domain.Movies;
using Domain.Movies.Contracts.Repositories;

namespace UnitTests.Application.Movies.Fakes.Repositories;

public sealed class FakeMovieRepository : IMovieRepository
{
    public List<Movie> Movies { get; } = new();
    
    public Exception? Exception { get; set; }
    
    public Task<Optional<Movie>> ById(MovieId id)
    {
        Movie? movie = Movies.FirstOrDefault(m => m.Id.Equals(id));
        
        return Task.FromResult(Optional.Of<Movie>(movie));
    }

    public Task Save(Movie movie)
    {
        if (Exception is not null)
        {
            throw Exception;
        }
        
        int existingMovieIndex = Movies.FindIndex(m => m.Id.Equals(movie.Id));
        
        if (existingMovieIndex != -1)
        {
            Movies[existingMovieIndex] = movie;
        }
        else
        {
            Movies.Add(movie);
        }
        
        return Task.CompletedTask;
    }

    public Task Remove(Movie movie)
    {
        if (Exception is not null)
        {
            throw Exception;
        }

        Movies.Remove(movie);
        
        return Task.CompletedTask;
    }
}