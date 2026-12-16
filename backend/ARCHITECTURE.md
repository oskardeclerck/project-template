# Architecture

The backend is one ASP.NET Core deployment. The four projects separate catalog rules, use cases, HTTP and database adapters, and startup wiring.

| Project | Responsibility |
| --- | --- |
| [Domain](src/Domain) | Owns the `Movie` entity and its rules for title, description, genre, and running time. |
| [Application](src/Application) | Runs movie use cases and defines the read contracts for details and paginated search. |
| [Infrastructure](src/Infrastructure) | Implements the HTTP controllers, structured error handling, PostgreSQL queries, and EF Core repositories. |
| [Main](src/Main) | Registers the modules, applies database migrations at startup, and exposes the HTTP application. |

## Creating and reading a movie

The [Movies controller](src/Infrastructure/WebApi/Controllers/Movies/MoviesController.cs) binds the create request and calls the [create use case](src/Application/Movies/CreateMovie.cs). The [domain entity](src/Domain/Movies/Movie.cs) enforces the movie rules. The use case saves through the repository and commits the write through the unit of work before the controller returns `201 Created` with the details URL. Updates use the movie already tracked by the write context. If another request has removed it before the write commits, the API returns `404`.

The [list query](src/Infrastructure/Persistence/EntityFramework/Queries/Movies/GetMoviesQuery.cs) reads from the same table through a separate read context. For a title search such as `spirited`, it filters the rows, orders them by title and ID, and returns matching movies with pagination metadata. [Liveness](src/Main/Modules/WebApi/WebApiModule.cs) checks that the process responds. Readiness includes the database check.

See the [backend README](README.md) for setup, the [Movies API contract](../docs/research/other/technology-choices.md#movies-api-contract) for request outcomes, and the [Movies table](../docs/research/database/tables/movies.md) for database rules.
