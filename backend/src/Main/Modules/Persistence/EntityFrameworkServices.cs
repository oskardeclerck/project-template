using Application.Movies.Contracts.Queries;
using Domain.Movies.Contracts.Repositories;
using Domaincrafters.Application;
using Infrastructure.Persistence.EntityFramework.Contexts;
using Infrastructure.Persistence.EntityFramework.Contexts.PostgreSQL;
using Infrastructure.Persistence.EntityFramework.Queries.Movies;
using Infrastructure.Persistence.EntityFramework.Repositories.Movies;
using Infrastructure.Persistence.EntityFramework.UnitOfWork;
using Main.Modules.Shared.Extensions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Main.Modules.Persistence;

public static class EntityFrameworkServices
{
    public static IServiceCollection AddEntityFrameworkServices(
        this IServiceCollection services, 
        IConfiguration configuration
    )
    {
        services
            .AddDbContext(configuration)
            .AddRepositories()
            .AddQueries()
            .AddScoped<IUnitOfWork, EntityFrameworkUnitOfWork>();
        
        return services;
    }

    public static WebApplication ApplyMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var domainContextBase = scope.ServiceProvider.GetRequiredService<DomainContextBase>();

        domainContextBase.Database.Migrate();
        
        return app;
    }

    private static IServiceCollection AddDbContext(
        this IServiceCollection services, 
        IConfiguration configuration
    )
    {
        string databaseProvider = configuration.GetRequiredString("Database:Provider");

        switch (databaseProvider)
        {
            case "PostgreSQL":
                string connectionString = BuildPostgresConnectionString(configuration);
                    
                services.AddDbContext<DomainContextBase, DomainContextPostgres>(o =>
                {
                    o.UseNpgsql(connectionString);
                })
                .AddDbContext<QueryContextBase, QueryContextPostgres>(o =>
                {
                    o.UseNpgsql(connectionString);
                });
                
                break;
            default:
                throw new NotSupportedException($"Database provider '{databaseProvider}' is not supported.");
        }

        return services;
    }
    
    private static string BuildPostgresConnectionString(IConfiguration configuration)
    {
        string connectionString = configuration.GetRequiredString("Database:ConnectionString");
        NpgsqlConnectionStringBuilder builder = new(connectionString)
        {
            Username = configuration.GetRequiredString("Database:Username"),
            Password = configuration.GetRequiredString("Database:Password")
        };

        return builder.ConnectionString;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services
            .AddScoped<IMovieRepository, MovieRepository>();
    }
    
    private static IServiceCollection AddQueries(this IServiceCollection services)
    {
        return services
            .AddScoped<IGetMoviesQuery, GetMoviesQuery>()
            .AddScoped<IGetMovieByIdQuery, GetMovieByIdQuery>();
    }
}
