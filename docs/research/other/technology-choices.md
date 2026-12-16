# Technology and architecture decisions

## Application boundaries

| Area | Decision and reason |
| --- | --- |
| Web UI | Vue 3, TypeScript, Vue Router, and Vite support a static single-page catalog with route-based film pages, shared form controls, and a typed API client. [Vue tooling guide](https://vuejs.org/guide/scaling-up/tooling). |
| Backend | One ASP.NET Core application on .NET 10 handles film queries and updates. Keeping the catalog in one deployment fits its shared data and release lifecycle. [Microsoft .NET lifecycle](https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-and-net-core). |
| Persistence | PostgreSQL 18 stores the collection. EF Core 10 and Npgsql implement the read and write ports. The same PostgreSQL major version is configured locally and on Azure. [EF Core 10 compatibility](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew), [Azure PostgreSQL versions](https://learn.microsoft.com/en-us/azure/postgresql/configure-maintain/concepts-supported-versions). |
| Hosting | Azure Static Web Apps Standard serves the frontend and links to Azure Linux App Service for requests under `/api`. App Service reaches PostgreSQL Flexible Server using virtual network integration and resolves its database password from Key Vault using a managed identity. [Azure linked App Service API](https://learn.microsoft.com/en-us/azure/static-web-apps/apis-app-service). |

[Domain](../../../backend/src/Domain) owns movie rules. [Application](../../../backend/src/Application) coordinates use cases and defines read contracts. [Infrastructure](../../../backend/src/Infrastructure) adapts HTTP and EF Core to the inner contracts. [Main](../../../backend/src/Main) wires the modules and applies migrations during startup. The [frontend](../../../frontend/src) keeps presentation and routing apart from its typed HTTP adapter. The [dependency declarations](../../../backend/Directory.Packages.props), [frontend lockfile](../../../frontend/package-lock.json), and [Terraform constraints](../../../infra/envs/prod/versions.tf) record the checkout’s selected versions.

## Movies API contract

| Request | Successful outcome | Representative failure |
| --- | --- | --- |
| `GET /api/movies?search=budapest&pageNumber=1&pageSize=10` | `200` with items and pagination metadata. Search matches a case-insensitive title substring. Results sort by title, then ID. | Invalid pagination input receives `400`. |
| `GET /api/movies/{id}` | `200` with one movie in the response envelope. | A missing movie receives `404`. |
| `POST /api/movies` | `201` with the new ID and a `Location` for the detail resource. | Invalid request or domain values receive `400` or `422`. |
| `PUT /api/movies/{id}` | `204` after saving the supplied movie details. | A missing movie receives `404`. Invalid input receives `400` or `422`. |
| `DELETE /api/movies/{id}` | `204` after removing the record. | A missing movie receives `404`. |

Writes submit the movie fields documented in the [data model](../database/tables/movies.md), excluding the server-generated ID. Release dates are calendar dates. The [controller](../../../backend/src/Infrastructure/WebApi/Controllers/Movies/MoviesController.cs) defines the HTTP contract. The frontend maps structured problem responses into field feedback or an error message. List and detail requests offer retry where applicable. Catalog reads and writes are available without end-user sign-in. GitHub Actions uses its Azure deployment identity for delivery.

## From local development to production

| Environment | Configuration and verification |
| --- | --- |
| Local | Vite uses the API at `http://localhost:5024/api`. [Docker Compose](../../../backend/config/docker-compose.yml) runs PostgreSQL with a named volume. Exercise the full stack by creating a film through the UI and reopening it after restarting the API with the database volume in place. |
| Staging | [The staging workflow](../../../.github/workflows/release-and-destroy-staging.yml) runs on qualifying pushes to `main` or by manual dispatch. The deployed frontend uses a relative `/api` path. The workflow opens a review issue and proceeds to destroy staging after the configured approval. |
| Production | [The production workflow](../../../.github/workflows/release-prod.yml) is dispatched against the stable tag for the reviewed commit. The current [production root](../../../infra/envs/prod/main.tf) configures a Cloudflare-proxied short hostname that redirects to the `www` form, preserving path and query. The `www` record is a DNS-only CNAME to Azure Static Web Apps, where the custom domain is configured. The [release strategy](../../runbooks/release-strategy.md) covers promotion and redeploying a previous tag. Releasing an older application build and recovering database data are separate operations. |

## Operational checks

| Scenario | Expected result |
| --- | --- |
| The catalog API is temporarily unavailable. | The browser reports the failed load and offers a retry from the list or details screen. |
| The reviewer opens a release candidate in staging. | The reviewer can find a film, create and edit an entry, and delete it before approving staging teardown. |
| A visitor opens the production short hostname. | The redirect leads to the canonical hostname over HTTPS and preserves the path and query string. |

Deployment behavior describes the repository configuration. Live Azure, GitHub Actions, and DNS behavior require an environment check.

## Legend

Diagrams use Arial with a sans-serif fallback, a white canvas, dark gray labels and connectors, and pale blue fill for elements inside the system boundary. External elements and wireframes use neutral fills. Each visual explains its own lines and symbols. API means application programming interface, C4 diagram levels used here are context and container, EF Core means Entity Framework Core, DNS means Domain Name System, CNAME means canonical name, and HTTPS means Hypertext Transfer Protocol Secure.
