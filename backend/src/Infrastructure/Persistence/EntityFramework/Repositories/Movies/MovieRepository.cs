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

    public async Task Save(Movie entity)
    {
        bool entityExists = await domainContextBase.Movies
            .AsNoTracking()
            .AnyAsync(m => m.Id == entity.Id);

        if (entityExists)
        {
            domainContextBase.Movies.Update(entity);
            return;
        }

        domainContextBase.Movies.Add(entity);
    }

    public Task Remove(Movie entity)
    {
        domainContextBase.Movies.Remove(entity);
        return Task.CompletedTask;
    }
}
