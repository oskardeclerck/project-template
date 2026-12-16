# Architecture

The [staging](envs/staging/main.tf) and [production](envs/prod/main.tf) roots assemble shared Terraform modules. Their Azure Blob Storage state keys are separate. Both roots deploy a Vue frontend, an ASP.NET Core API, and a private PostgreSQL database.

## Serving a movie details page

Azure Static Web Apps serves the frontend. When a visitor opens a movie, Static Web Apps forwards the frontend’s `/api/movies/{id}` request to the linked Azure Linux App Service. App Service resolves the database password from Azure Key Vault using its user-assigned managed identity. The API connects to PostgreSQL Flexible Server through App Service’s virtual network integration and the private DNS zone.

Staging uses the Static Web Apps default hostname. Production adds a Cloudflare-proxied short hostname and a redirect that preserves the path and query string. The canonical `www` hostname uses a DNS-only CNAME to Static Web Apps, where Azure manages the custom-domain binding.

See the [container diagram](../docs/research/c4/container-diagram.svg) for runtime relationships and [environment setup](../docs/runbooks/environment-setup.md) for the infrastructure the workflows depend on.
