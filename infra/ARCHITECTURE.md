# Architecture

The [staging](envs/staging/main.tf) and [production](envs/prod/main.tf) roots assemble shared Terraform modules. Their Azure Blob Storage state keys are separate. Both roots deploy a Vue frontend, an ASP.NET Core API, and a private PostgreSQL database.

## Serving a film page

Azure Static Web Apps serves the frontend and forwards requests under `/api` to the linked Azure Linux App Service. The API resolves the database password from Azure Key Vault through its user-assigned managed identity. App Service reaches PostgreSQL Flexible Server using virtual network integration and the private DNS zone.

Staging uses the Static Web Apps default hostname. Production adds a Cloudflare-proxied short hostname and a redirect that preserves the path and query string. The canonical `www` hostname uses a DNS-only CNAME to Static Web Apps, where Azure manages the custom-domain binding.

See the [container diagram](../docs/research/c4/container-diagram.svg) for runtime relationships and [environment setup](../docs/runbooks/environment-setup.md) for the infrastructure the workflows depend on.
