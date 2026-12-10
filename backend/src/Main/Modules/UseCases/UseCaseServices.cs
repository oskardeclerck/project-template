using Application.Movies;
using Application.Movies.Contracts.Data;
using Application.Movies.Contracts.Queries;
using Application.Shared.Pagination;
using Domain.Movies.Contracts.Repositories;
using Domaincrafters.Application;

namespace Main.Modules.UseCases;

public static class UseCaseServices
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        return services
            .AddCreateMovie()
            .AddGetMovies()
            .AddGetMovieById()
            .AddUpdateMovie()
            .AddDeleteMovie();
    }

    private static IServiceCollection AddCreateMovie(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<CreateMovieInput, Task<string>>>(sp =>
            {
                var movieRepository = sp.GetRequiredService<IMovieRepository>();
                var unitOfWork = sp.GetRequiredService<IUnitOfWork>();
                var logger = sp.GetRequiredService<ILogger<CreateMovie>>();

                return new CreateMovie(movieRepository, unitOfWork, logger);
            });
    }

    private static IServiceCollection AddGetMovies(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<GetMoviesInput, Task<PagedResult<MovieData>>>>(sp =>
            {
                var getMoviesQuery = sp.GetRequiredService<IGetMoviesQuery>();

                return new GetMovies(getMoviesQuery);
            });
    }

    private static IServiceCollection AddGetMovieById(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<GetMovieByIdInput, Task<MovieData>>>(sp =>
            {
                var getMovieByIdQuery = sp.GetRequiredService<IGetMovieByIdQuery>();

                return new GetMovieById(getMovieByIdQuery);
            });
    }

    private static IServiceCollection AddUpdateMovie(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<UpdateMovieInput, Task>>(sp =>
            {
                var movieRepository = sp.GetRequiredService<IMovieRepository>();
                var unitOfWork = sp.GetRequiredService<IUnitOfWork>();
                var logger = sp.GetRequiredService<ILogger<UpdateMovie>>();

                return new UpdateMovie(movieRepository, unitOfWork, logger);
            });
    }

    private static IServiceCollection AddDeleteMovie(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<DeleteMovieInput, Task>>(sp =>
            {
                var movieRepository = sp.GetRequiredService<IMovieRepository>();
                var unitOfWork = sp.GetRequiredService<IUnitOfWork>();
                var logger = sp.GetRequiredService<ILogger<DeleteMovie>>();

                return new DeleteMovie(movieRepository, unitOfWork, logger);
            });
    }
}
