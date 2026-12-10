using Domaincrafters.Domain;

namespace Domain.Movies.Contracts.Repositories;

public interface IMovieRepository : IRepository<Movie, MovieId>
{
    
}
