using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.Contexts.PostgreSQL;

public sealed class DomainContextPostgres(DbContextOptions<DomainContextPostgres> options) : DomainContextBase(options)
{
}
