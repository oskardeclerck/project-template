# Architecture

The Movie App backend is one ASP.NET Core application. Its four .NET projects each have a separate responsibility. A use case is an action the application supports, such as creating a movie; the API translates a browser request into that action.

| Project | Responsibility |
| --- | --- |
| [Domain](src/Domain) | Owns the `Movie` entity and its rules for title, description, genre, and running time. |
| [Application](src/Application) | Runs the movie use cases and defines which data the list and details queries need. |
| [Infrastructure](src/Infrastructure) | Connects the application to HTTP and PostgreSQL. It contains controllers, structured errors, database queries, and EF Core repositories. |
| [Main](src/Main) | Starts the API, connects the modules, and applies pending database migrations. |

## Creating and reading a movie

1. The [Movies controller](src/Infrastructure/WebApi/Controllers/Movies/MoviesController.cs) receives the request from the frontend and calls the [create use case](src/Application/Movies/CreateMovie.cs).
2. The [Movie domain entity](src/Domain/Movies/Movie.cs) checks the catalog rules, such as a valid title and running time.
3. The use case saves through a repository (the abstraction for movie storage) and commits the database operation through the unit of work. The controller returns `201 Created` with the details URL.

For updates, the write context keeps track of the loaded movie. If another request removes it before the write commits, the API returns `404` rather than restoring the deleted movie.

The [list query](src/Infrastructure/Persistence/EntityFramework/Queries/Movies/GetMoviesQuery.cs) reads from the same table through a separate read context. For a title search such as `spirited`, it filters the rows, orders them by title and ID, and returns matching movies with pagination metadata. [Health checks](src/Main/Modules/WebApi/WebApiModule.cs) expose `/health/liveness` to show that the process responds and `/health/readiness` to check the database connection too.

See the [backend README](README.md) for setup, the [Movies API contract](../docs/research/other/technology-choices.md#movies-api-contract) for request outcomes, and the [Movies table](../docs/research/database/tables/movies.md) for database rules.
