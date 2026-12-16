# Environment setup

Use this runbook before the first infrastructure check or release. Local development uses the [backend](../../backend/README.md) and [frontend](../../frontend/README.md) quick starts.

## Azure prerequisites

Both roots target Azure West Europe. Use the exact resource group, storage account, and container names from the intended revision. The workflows initialize the Terraform backend before provisioning the application resources.

| Owner | Where | Prepare and verify |
| --- | --- | --- |
| Azure subscription administrator | Staging and production | Confirm the workload resource group named in [staging values](../../infra/envs/staging/variables.auto.tfvars) or [production values](../../infra/envs/prod/variables.auto.tfvars) already exists. Verify provider registration in the subscription for the namespaces the modules use, including `Microsoft.Web`, `Microsoft.Network`, `Microsoft.DBforPostgreSQL`, `Microsoft.KeyVault`, and `Microsoft.ManagedIdentity`. The provider configuration disables automatic registration. |
| Azure state administrator | Shared state storage | Confirm the resource group, storage account, and blob container in [staging backend settings](../../infra/envs/staging/backend.tf) and [production backend settings](../../infra/envs/prod/backend.tf). The roots use separate blob keys. Give the relevant GitHub deployment identity blob data access at the container scope, typically **Storage Blob Data Contributor**. Verify that initialization can access the intended container and state key. [HashiCorp Azure backend authentication](https://developer.hashicorp.com/terraform/language/backend/azurerm). |
| Azure identity administrator | Each workload resource group and the corresponding GitHub environment | Configure Microsoft Entra federation for the repository’s actual owner, name, and environment. Grant the identity the permissions needed to manage the resources of that environment. Check that the **Login to Azure** step succeeds and that the plan targets the intended resource group. [GitHub OIDC in Azure](https://docs.github.com/en/actions/how-tos/secure-your-work/security-harden-deployments/oidc-in-azure). |
| Cloudflare zone owner | Production | Confirm the zone ID and subdomain label in the [production values](../../infra/envs/prod/variables.auto.tfvars). Terraform reads the domain name from that zone. Provide a token scoped to the zone with access to read its details and manage DNS records and the dynamic redirect ruleset. Coordinate ownership if the zone already has a redirect ruleset. Review the production plan before it is applied. [Cloudflare Single Redirects](https://developers.cloudflare.com/rules/url-forwarding/single-redirects/). |

## GitHub configuration

The repository maintainer creates the `staging` and `prod` environments. Allow only `main` and `v*` tags for staging and only `v*` tags for production. Keep GitHub Issues available for the staging teardown approval. The workflows declare `id-token: write` for Azure federation. The [staging approval job](../../.github/workflows/release-and-destroy-staging.yml) requests `issues: write` and defaults to the repository owner. Set the optional repository variable `STAGING_APPROVERS` to a comma-separated list of GitHub usernames to choose different approvers. For a repository owned by an organization, configure an individual approver with access to the repository.

| Name | Store as | Scope and source |
| --- | --- | --- |
| `AZURE_TENANT_ID` | Variable | Repository scope. Microsoft Entra tenant ID used by both environments. |
| `AZURE_SUBSCRIPTION_ID` | Variable | Repository scope. Azure subscription ID used by both environments. |
| `AZURE_CLIENT_ID` | Variable | Environment scope. Client ID of the Azure identity federated with that GitHub environment. |
| `AZURE_POSTGRESQL_FLEXIBLE_SERVER_ADMINISTRATOR_PASSWORD` | Secret | Environment scope. PostgreSQL administrator password for the corresponding environment. |
| `CLOUDFLARE_API_TOKEN` | Secret | Production environment. Obtain from the owner of the configured Cloudflare zone. |

The workflows pass the database password to Terraform. Terraform stores it in Key Vault and configures App Service with a reference to that secret. The App Service settings include `Database__Provider`, `Database__ConnectionString`, `Database__Username`, and `Database__Password`. The frontend receives its public API path at build time.

## Plan environments (setup required)

Create `staging-plan` and `prod-plan` separately from `staging` and `prod`. Do not reuse deployment identities, tokens, or real database passwords. Configure the plan environments to allow pull request merge refs and `main` only, require independent approval of the exact candidate before releasing credentials, prevent self-review and admin bypass, and keep untrusted fork PRs away from authenticated jobs. If the repository plan cannot enforce this review gate, use a separately trusted planning service instead. Keep the existing deployment environment restrictions unchanged.

| Name | Store as | Scope and source |
| --- | --- | --- |
| `AZURE_PLAN_CLIENT_ID` | Variable | Each plan environment; distinct Entra application with federation for that exact plan environment. |
| `CLOUDFLARE_PLAN_API_TOKEN` | Secret | `prod-plan` only; read access to the target zone, DNS records and redirect rules. |
| `PLAN_ENABLED` | Variable | Each plan environment; set to `true` only after all prerequisites below are verified. |

Before enabling plans:

- Give each planning identity only the resource/provider read operations needed to calculate its own plan, with narrowly scoped state access and required state locking. The two current state keys share a container; verify that neither planning identity can read or mutate the other environment's state. Do not copy deployment grants. Remote state can contain deployment credentials, including the Static Web App API key, so treat approval of access to it as privileged even when the identity is read-only.
- The current Key Vault module derives its administrative access policy from the executing identity. Before enabling a distinct plan identity, make the desired deployment principal an explicit stable configuration input shared by plan and apply, so a plan does not propose changing the Key Vault administrator to the planner. Verify the provider's refresh permissions, including sensitive resource reads. Do not grant write or deployment permissions just to make the plan pass.
- Terraform uses a non-secret placeholder for the write-only ephemeral database password when planning. The actual deployment password stays exclusively in deployment environments; verify the placeholder satisfies provider validation and that the write-only version controls the expected change.
- Verify exact-ref approval enforcement and access boundaries before setting `PLAN_ENABLED`. Require `validate`, `plan (staging)` and `plan (prod)` in addition to the frontend and backend checks on `main`. Until setup is complete, the plan jobs deliberately fail closed and the pull request cannot merge.

## Verify the first plan

1. Confirm the repository, environment, state key, and subscription before beginning. The [infrastructure workflow](../../.github/workflows/infra-check.yml) runs Terraform init, validate, and plan for both environments on every pull request to `main` and on relevant infrastructure pushes to `main`, never on a tag push.
2. Open each environment’s job and check that Azure login, state initialization, validation, and planning succeed. Review the complete plan, including unexpected replacements or deletions. The plan jobs perform no apply.
3. For the first staging deployment, use the [release strategy](release-strategy.md). Use the review URL to verify the catalog workflow and confirm the staging destroy job succeeds. Verify production DNS and HTTPS only after a production release.
