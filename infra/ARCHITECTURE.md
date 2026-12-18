# Architecture

The [staging](envs/staging/main.tf) and [production](envs/prod/main.tf) Terraform roots assemble shared modules. Both deploy the Vue frontend, ASP.NET Core API and private PostgreSQL database of the Movie App example, using separate workload resource groups and deployment state keys. Reusing the modules avoids maintaining two versions of the same resource definitions; separate roots and state keys tell Terraform which environment to manage. The actual permission boundaries are the deployment identities, workload resource groups and environment rules. Both deployment identities can access the shared deployment state container; separate keys are records, not independent access controls.

## Serving a movie details page

1. Azure Static Web Apps serves the web application. When a visitor opens a movie, the frontend sends a request to `/api/movies/{id}`. Static Web Apps forwards that request to the linked Azure Linux App Service hosting the backend. A relative API path lets the browser use the same public origin as the frontend rather than needing a separate public API URL.
2. The backend obtains the database password through Azure Key Vault. It uses a managed identity (an Azure-provided identity for a service) to access the secret instead of storing the password in the app code. The example uses its database administrator account, including for startup migrations; real projects should evaluate separate migration and least-privilege runtime accounts.
3. App Service connects to PostgreSQL Flexible Server using a private network and private DNS zone so the database does not need to be publicly reachable; the API reads the movie and returns its details to the browser.

Staging uses the Static Web Apps default hostname. Production adds a Cloudflare-proxied short hostname and a redirect that preserves the path and query string. The canonical `www` hostname uses a DNS-only CNAME to Static Web Apps, where Azure manages the custom-domain binding. The short hostname is a convenient alternative, while redirecting it to a single canonical address avoids serving the site under two different public URLs.

## Infrastructure management

CI uses separate planning identities and isolated planning state with `terraform plan -input=false` and normal locking. Planning identities are read-only on workload resources, but can lock/write their own isolated planning blob; they cannot access deployment state. CI does not explicitly reject populated workload groups. Its plan is speculative when the planning state is empty, not a drift check. The release and destroy workflows use actual deployment state with normal locking. See [planning access and state](../docs/runbooks/environment-setup.md#planning-access-and-state) and [release strategy](../docs/runbooks/release-strategy.md).

See the [container diagram](../docs/research/c4/container-diagram.svg) for runtime relationships and the [Infrastructure README](README.md) for checks and configuration.
