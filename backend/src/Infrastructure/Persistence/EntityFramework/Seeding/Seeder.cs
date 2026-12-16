using Domain.Movies;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EntityFramework.Seeding;

public static class Seeder
{
    private static readonly IList<Movie> Movies =
    [
        Movie.Create(
            "Arrival",
            "A linguist is recruited to communicate with visitors whose spacecraft have appeared around the world.",
            "Science fiction",
            116,
            new DateOnly(2016, 11, 11),
            new MovieId("ade4a1d1-0450-44ac-a04f-9c1f4a2a6b4d")
        ),
        Movie.Create(
            "Spirited Away",
            "A young girl takes a job in a bathhouse for spirits while looking for a way to free her parents.",
            "Animation",
            125,
            new DateOnly(2001, 7, 20),
            new MovieId("3ddfdfd5-c608-48b7-b74f-926a1a6bcf4a")
        ),
        Movie.Create(
            "The Grand Budapest Hotel",
            "A hotel concierge and his lobby boy become entangled in a dispute over a valuable painting.",
            "Comedy",
            100,
            new DateOnly(2014, 3, 7),
            new MovieId("6a2d695e-f606-43de-b583-4196a1c60d75")
        )
    ];
    
    public static void Seed(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>().HasData(Movies);
    }
}
