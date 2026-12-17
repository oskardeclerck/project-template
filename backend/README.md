# Backend

The ASP.NET Core API reads and updates the Movie App catalog in PostgreSQL. You can run it on your computer without cloud access.

## Quick start

1. Install the .NET 10 SDK and Docker with the Compose plugin. Open a terminal in the repository root (the folder containing this project’s main README). If `backend/config/postgres.env` does not already exist, copy the example environment file, then open the new file in your editor. Set `POSTGRES_DB=database` and choose your own local `POSTGRES_USER` and `POSTGRES_PASSWORD`. Do not commit the new file; it is ignored by Git. Docker provides the project's database version without requiring a separate PostgreSQL installation. Start Docker Desktop or another Docker engine, start PostgreSQL and wait until the service is healthy.

   ```sh
   cp backend/config/postgres.env.example backend/config/postgres.env
   ```

   After editing the new file, run:

   ```sh
   docker compose -f backend/config/docker-compose.yml up -d
   docker compose -f backend/config/docker-compose.yml ps
   ```

2. From the repository root, give the API the same database credentials using .NET user secrets (development-only settings stored outside the repository). Replace the angle-bracketed values with the username and password you chose in step 1 before running the commands. [ASP.NET Core Secret Manager](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0).

   ```sh
   dotnet user-secrets set "Database:Username" "<local username>" --project backend/src/Main/Main.csproj
   dotnet user-secrets set "Database:Password" "<local password>" --project backend/src/Main/Main.csproj
   ```

3. Start the API. Startup applies pending database migrations (changes to the database schema) so the database matches the application's expected structure without a separate manual local setup step. Keep this terminal running while you open the frontend in a second terminal. Open the Swagger UI at `http://localhost:5024/swagger` or request `http://localhost:5024/api/movies` to check the catalog.

   ```sh
   dotnet run --project backend/src/Main/Main.csproj --launch-profile http
   ```

## Configuration

| Setting | Local value or purpose |
| --- | --- |
| `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` | Set in the ignored `backend/config/postgres.env` file before initializing the Docker volume. Use `database` for the default database name. |
| `Database:Provider` | `PostgreSQL`, configured in [appsettings.Development.json](src/Main/appsettings.Development.json). |
| `Database:Username`, `Database:Password` | User secrets matching the local PostgreSQL credentials. |
| `Database:ConnectionString` | Defaults to `localhost:5432` and database `database`. The API takes the credentials from the separate username and password settings. |
| `WebApi:Cors:Origins` | Development allows the frontend at `http://localhost:5173`. |

For hosted settings, see [environment setup](../docs/runbooks/environment-setup.md#github-variables-and-secrets). When reusing the template, use a unique `UserSecretsId` in [Main.csproj](src/Main/Main.csproj) and a unique Compose project name in [docker-compose.yml](config/docker-compose.yml) (or consistently use `docker compose -p <project>`). This prevents another project from using the same initialized local database or development credentials. Use only disposable development data; the example maps port 5432 on the host. Restrict its binding to localhost or an appropriately isolated network when needed, and change conflicting local ports together with the API connection settings.

## Tests

Run from the repository root. The unit tests check movie rules and use cases using test substitutes for storage; they do not require a running PostgreSQL database. This keeps checks quick and focused on behavior, though they do not prove that the real database connection works. The command restores dependencies, builds and runs the tests. CI runs the same steps separately in [Backend Check](../.github/workflows/backend-check.yml).

```sh
dotnet test backend/Backend.sln --configuration Release
```

## Troubleshooting

- **PostgreSQL cannot start.** Run `docker compose -f backend/config/docker-compose.yml logs postgres`. Confirm that Docker is running, the environment file exists, and port 5432 is available. If an existing volume uses different credentials, use the matching credentials rather than deleting a database with data you need.
- **The API reports a connection or authentication error.** Check that PostgreSQL is healthy and its database and credentials match the API settings. PostgreSQL uses the existing credentials when it starts from an already initialized volume.
- **The frontend cannot reach the API.** Check `http://localhost:5024/health/readiness` directly and confirm the frontend origin is the one configured for development.
