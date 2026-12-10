using Application.Movies.Contracts.Data;
using Infrastructure.Persistence.EntityFramework.Configurations.Movies;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.Contexts;

public abstract class QueryContextBase : DbContext
{
    public DbSet<MovieData> Movies { get; set; }

    protected QueryContextBase(DbContextOptions options) : base(options)
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new MovieDataConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
