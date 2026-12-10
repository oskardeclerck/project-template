using Domaincrafters.Application;
using Infrastructure.Persistence.EntityFramework.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.UnitOfWork;

public class EntityFrameworkUnitOfWork(DomainContextBase domainContextBase) : IUnitOfWork
{
    private readonly DbContext _domainContextBase = domainContextBase;

    public Task Do(Func<Task>? action = null)
    {
        return _domainContextBase.SaveChangesAsync();
    }
}
