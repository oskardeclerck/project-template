using Aornis;
using Domain.Movies;
using Domain.Movies.Contracts.Repositories;
using Infrastructure.Persistence.EntityFramework.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.Repositories.Movies;

public sealed class MovieRepository(DomainContextBase domainContextBase) : IMovieRepository
{
    public async Task<Optional<Movie>> ById(MovieId id)
    {
        Movie? movie = await domainContextBase.Movies
            .SingleOrDefaultAsync(m => m.Id == id);

        return Optional.Of(movie);
    }

    public Task Save(Movie entity)
    {
        if (domainContextBase.Entry(entity).State == EntityState.Detached)
        {
            domainContextBase.Movies.Add(entity);
        }
        else
        {
            domainContextBase.Movies.Update(entity);
        }

        return Task.CompletedTask;
    }

    public Task Remove(Movie entity)
    {
        domainContextBase.Movies.Remove(entity);
        return Task.CompletedTask;
    }
}
