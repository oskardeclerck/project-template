using Application.Shared.Exceptions;
using Domain.Movies;
using Domaincrafters.Application;
using Infrastructure.Persistence.EntityFramework.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.UnitOfWork;

public class EntityFrameworkUnitOfWork(DomainContextBase domainContextBase) : IUnitOfWork
{
    private readonly DbContext _domainContextBase = domainContextBase;

    public async Task Do(Func<Task>? action = null)
    {
        try
        {
            await _domainContextBase.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exception)
            when (exception.Entries is [{ Entity: Movie movie }])
        {
            throw new NotFoundException($"Movie with id {movie.Id.Value} not found.");
        }
    }
}
