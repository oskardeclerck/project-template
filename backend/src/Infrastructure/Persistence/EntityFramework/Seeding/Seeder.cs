using Domain.Movies;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.Seeding;

public static class Seeder
{
    private static readonly IList<Movie> Movies =
    [
        Movie.Create(
            "Movie 1",
            "Description of movie 1",
            "Genre of movie 1",
            120,
            new DateOnly(2026, 1, 1),
            new MovieId("ade4a1d1-0450-44ac-a04f-9c1f4a2a6b4d")
        ),
        Movie.Create(
            "Movie 2",
            "Description of movie 2",
            "Genre of movie 2",
            120,
            new DateOnly(2026, 1, 1),
            new MovieId("3ddfdfd5-c608-48b7-b74f-926a1a6bcf4a")
        ),
        Movie.Create(
            "Movie 3",
            "Description of movie 3",
            "Genre of movie 3",
            120,
            new DateOnly(2026, 1, 1),
            new MovieId("6a2d695e-f606-43de-b583-4196a1c60d75")
        )
    ];
    
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>().HasData(Movies);
    }
}
