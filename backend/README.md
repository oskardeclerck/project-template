# Backend

## Quick start

1. Install the .NET 10 SDK and Docker with the Compose plugin. From the repository root, copy `backend/config/postgres.env.example` to `backend/config/postgres.env`, set `POSTGRES_DB=database`, and choose a local username and password. Start PostgreSQL and verify that the service becomes healthy.

   ```sh
   docker compose -f backend/config/docker-compose.yml up -d
   docker compose -f backend/config/docker-compose.yml ps
   ```

2. From the repository root, give the API the same local credentials using .NET user secrets. Replace the angle-bracketed values before running the commands. [ASP.NET Core Secret Manager](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0).

   ```sh
   dotnet user-secrets set "Database:Username" "<local username>" --project backend/src/Main/Main.csproj
   dotnet user-secrets set "Database:Password" "<local password>" --project backend/src/Main/Main.csproj
   ```

3. Start the API. Startup applies pending migrations. Open the Swagger UI at `http://localhost:5024/swagger` or request `http://localhost:5024/api/movies` to check the catalog.

   ```sh
   dotnet run --project backend/src/Main/Main.csproj --launch-profile http
   ```

## Configuration

| Setting | Local value or purpose |
| --- | --- |
| `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` | Set in the ignored `backend/config/postgres.env` file before initializing the Docker volume. Use `database` for the default database name. |
| `Database:Provider` | `PostgreSQL`, configured in [appsettings.Development.json](src/Main/appsettings.Development.json). |
| `Database:Username`, `Database:Password` | User secrets matching the local PostgreSQL credentials. |
| `Database:ConnectionString` | Defaults to `localhost:5432` and database `database`. Keep the `{username}` and `{password}` placeholders if overriding the host, port, or database. |
| `WebApi:Cors:Origins` | Development allows the frontend at `http://localhost:5173`. |

For hosted settings, see [environment setup](../docs/runbooks/environment-setup.md).

## Tests

Run from the repository root. The unit tests cover movie rules and use cases and use fakes for storage.

```sh
dotnet test backend/Backend.sln --configuration Release
```

## Troubleshooting

- **PostgreSQL cannot start.** Run `docker compose -f backend/config/docker-compose.yml logs postgres`. Check Docker is running, the environment file exists, and port 5432 is available.
- **The API reports a connection or authentication error.** Check that PostgreSQL is healthy and its database and credentials match the API settings. PostgreSQL uses the existing credentials when it starts from an already initialized volume.
- **The frontend cannot reach the API.** Check `http://localhost:5024/health/readiness` directly and confirm the frontend origin is the one configured for development.
