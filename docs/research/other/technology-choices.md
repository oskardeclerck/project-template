# Technology choices

These decisions explain the stack used by Movie App. Reassess them against the requirements of each new project rather than treating the entire example stack as mandatory.

## Application boundaries

| Area | Decision and reason |
| --- | --- |
| Web UI | Vue 3, TypeScript, Vue Router, and Vite support a static single-page catalog. Vue provides reusable UI components, TypeScript catches type errors before running the app, Vue Router gives film pages their own URLs, and Vite runs the local development server and builds the site. [Vue tooling guide](https://vuejs.org/guide/scaling-up/tooling). |
| Backend | One ASP.NET Core application on .NET 10 handles film queries and updates. Keeping the catalog in one deployment fits its shared data and release lifecycle. [Microsoft .NET lifecycle](https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-and-net-core). |
| Persistence | PostgreSQL 18 stores the collection. EF Core 10 and Npgsql connect the .NET application to the PostgreSQL database. A relational database fits the structured catalog and enforces data rules. EF Core maps .NET entities to it and manages schema changes through migrations. Matching the PostgreSQL major version locally and on Azure reduces compatibility differences. [EF Core 10 compatibility](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew), [Azure PostgreSQL versions](https://learn.microsoft.com/en-us/azure/postgresql/configure-maintain/concepts-supported-versions). |
| Hosting | Azure Static Web Apps Standard serves the frontend and links to Azure Linux App Service for requests under `/api`. Managed Azure services avoid having to maintain operating systems for the application. Static Web Apps Standard supports the separately hosted API while keeping browser requests under the same site. App Service reaches PostgreSQL Flexible Server using virtual network integration and resolves its database password from Key Vault using a managed identity. [Azure linked App Service API](https://learn.microsoft.com/en-us/azure/static-web-apps/apis-app-service). |
| Infrastructure | Terraform keeps cloud resource definitions in version-controlled code; shared modules keep common staging and production settings consistent. Cloudflare manages the production DNS records and short-hostname redirect. |
| Automation | GitHub Actions runs repeatable checks in the same repository as the code and connects their results to PRs. Release workflows reduce manual deployment steps while keeping production approval separate. |

The [frontend architecture](../../../frontend/ARCHITECTURE.md) traces a search from the movie list to the API. The [backend architecture](../../../backend/ARCHITECTURE.md) traces requests through the use cases and persistence. The [backend dependencies](../../../backend/Directory.Packages.props), [frontend lockfile](../../../frontend/package-lock.json), and [Terraform constraints](../../../infra/envs/prod/versions.tf) record the selected versions.

## Movies API contract

| Request | Successful outcome | Representative failure |
| --- | --- | --- |
| `GET /api/movies?search=spirited&pageNumber=1&pageSize=10` | `200` with items and pagination metadata. Search matches a case-insensitive title substring. Results sort by title, then ID. Pages past the end return an empty list with pagination metadata. | Invalid pagination input receives `400`. |
| `GET /api/movies/{id}` | `200` with one movie in the response envelope. | A malformed ID receives `400`; a valid ID for a missing movie receives `404`. |
| `POST /api/movies` | `201` with the new ID and a `Location` for the detail resource. | Invalid request or domain values receive `400` or `422`. |
| `PUT /api/movies/{id}` | `204` after saving the supplied movie details. | A valid ID for a missing movie receives `404`. Invalid ID or input receives `400` or `422` according to the error. |
| `DELETE /api/movies/{id}` | `204` after removing the record. | A malformed ID receives `400`; a valid ID for a missing movie receives `404`. |

Create and update requests contain the editable fields from the [Movies table](../database/tables/movies.md). The API generates the ID on creation. The [Movies controller](../../../backend/src/Infrastructure/WebApi/Controllers/Movies/MoviesController.cs) defines the HTTP responses, and the frontend displays structured errors as field feedback or an error message.

## Environments

Developers run the frontend, API and database locally. Staging is temporary and production is the live environment; Azure credentials for automatic plans are separate from release credentials.

The [backend](../../../backend/README.md#quick-start) and [frontend](../../../frontend/README.md#quick-start) quick starts cover local development. The [deployment architecture](../../../infra/ARCHITECTURE.md) explains how Azure hosts the same frontend and API in staging and production. The [release strategy](../../runbooks/release-strategy.md) records CI checks, staging review, production releases by tag, and recovery procedures. [Environment setup](../../runbooks/environment-setup.md) explains the five GitHub environments and the template’s isolated planning state.

## Legend

Diagrams use Arial with a sans-serif fallback, a white canvas, dark gray labels and connectors, and pale blue fill for elements inside the system boundary. External elements and wireframes use neutral fills. Each visual explains its own lines and symbols. API means application programming interface, HTTP means Hypertext Transfer Protocol, and EF Core means Entity Framework Core.
