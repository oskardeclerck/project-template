# Architecture

The backend is one ASP.NET Core deployment. The four projects separate catalog rules, use cases, HTTP and database adapters, and startup wiring.

| Project | Responsibility |
| --- | --- |
| [Domain](src/Domain) | Owns the `Movie` entity and its rules for title, description, genre, and running time. |
| [Application](src/Application) | Runs movie use cases and defines the read contracts for details and paginated search. |
| [Infrastructure](src/Infrastructure) | Implements the HTTP controllers, structured error handling, PostgreSQL queries, and EF Core repositories. |
| [Main](src/Main) | Registers the modules, applies database migrations at startup, and exposes the HTTP application. |

## Creating and reading a movie

The [Movies controller](src/Infrastructure/WebApi/Controllers/Movies/MoviesController.cs) binds the create request and calls the [create use case](src/Application/Movies/CreateMovie.cs). The [domain entity](src/Domain/Movies/Movie.cs) enforces the movie rules. The use case saves through the repository and commits the write through the unit of work before the controller returns `201 Created` with the details URL.

The [list query](src/Infrastructure/Persistence/EntityFramework/Queries/Movies/GetMoviesQuery.cs) uses a separate read context against the same table. It filters by title, orders by title and ID, and returns a page with metadata. [Liveness](src/Main/Modules/WebApi/WebApiModule.cs) checks that the process responds. Readiness includes the database check.

See the [backend README](README.md) for setup, the [API decisions](../docs/research/other/technology-choices.md) for request outcomes, and the [Movies data model](../docs/research/database/tables/movies.md) for database rules.
