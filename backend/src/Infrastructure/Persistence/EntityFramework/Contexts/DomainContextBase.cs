using Domain.Movies;
using Infrastructure.Persistence.EntityFramework.Configurations.Movies;
using Infrastructure.Persistence.EntityFramework.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.Contexts;

public abstract class DomainContextBase : DbContext
{
    public DbSet<Movie> Movies { get; set; }

    protected DomainContextBase(DbContextOptions options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new MovieDomainConfiguration());
        
        base.OnModelCreating(modelBuilder);

        modelBuilder.Seed();
    }
}
