# Architecture

The [staging](envs/staging/main.tf) and [production](envs/prod/main.tf) Terraform roots assemble shared modules. Both deploy the Vue frontend, ASP.NET Core API and private PostgreSQL database of the Movie App example, using separate workload resource groups and deployment state keys.

## Serving a movie details page

1. Azure Static Web Apps serves the web application. When a visitor opens a movie, the frontend sends a request to `/api/movies/{id}`. Static Web Apps forwards that request to the linked Azure Linux App Service hosting the backend.
2. The backend obtains the database password through Azure Key Vault. It uses a managed identity (an Azure-provided identity for a service) to access the secret instead of storing the password in the app code.
3. App Service connects to PostgreSQL Flexible Server using a private network and private DNS zone; the API reads the movie and returns its details to the browser.

Staging uses the Static Web Apps default hostname. Production adds a Cloudflare-proxied short hostname and a redirect that preserves the path and query string. The canonical `www` hostname uses a DNS-only CNAME to Static Web Apps, where Azure manages the custom-domain binding.

## Infrastructure management

CI checks the desired configuration using the read-only identities and isolated planning snapshots. Only the release and destroy workflows use the deployment identities and actual deployment state, with normal locking. The two forms of state have different purposes: an empty snapshot is safe for planning this empty template, whereas the real state tracks resources that Terraform has created. See [planning access and state](../docs/runbooks/environment-setup.md#planning-access-and-state) for its limits and [release strategy](../docs/runbooks/release-strategy.md) for the deployment lifecycle.

See the [container diagram](../docs/research/c4/container-diagram.svg) for runtime relationships and the [Infrastructure README](README.md) for checks and configuration.
