using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.Contexts.PostgreSQL;

public sealed class QueryContextPostgres(DbContextOptions<QueryContextPostgres> options) : QueryContextBase(options)
{
}
