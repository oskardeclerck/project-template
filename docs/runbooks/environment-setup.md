# Environment setup

Use this runbook before the first infrastructure check or release. Local development uses the [backend](../../backend/README.md) and [frontend](../../frontend/README.md) quick starts.

## Azure prerequisites

Both roots target Azure West Europe. Use the exact resource group, storage account, and container names from the intended revision. The workflows initialize the Terraform backend before provisioning the application resources.

| Owner | Where | Prepare and verify |
| --- | --- | --- |
| Azure subscription administrator | Staging and production | Confirm the workload resource group named in [staging values](../../infra/envs/staging/variables.auto.tfvars) or [production values](../../infra/envs/prod/variables.auto.tfvars) already exists. Verify provider registration in the subscription for the namespaces the modules use, including `Microsoft.Web`, `Microsoft.Network`, `Microsoft.DBforPostgreSQL`, `Microsoft.KeyVault`, and `Microsoft.ManagedIdentity`. The provider configuration disables automatic registration. |
| Azure state administrator | Shared state storage | Confirm the resource group, storage account, and blob container in [staging backend settings](../../infra/envs/staging/backend.tf) and [production backend settings](../../infra/envs/prod/backend.tf). The roots use separate blob keys. Give the relevant GitHub deployment identity blob data access at the container scope, typically **Storage Blob Data Contributor**. Verify that initialization can access the intended container and state key. [HashiCorp Azure backend authentication](https://developer.hashicorp.com/terraform/language/backend/azurerm). |
| Azure identity administrator | Each workload resource group and the corresponding GitHub environment | Configure Microsoft Entra federation for the repository’s actual owner, name, and environment. Grant each deployment identity the permissions needed to manage its own environment. Plan identities must be separate; complete the planning prerequisites below before granting them cloud access. Check that Azure login targets the intended resource group. [GitHub OIDC in Azure](https://docs.github.com/en/actions/how-tos/secure-your-work/security-harden-deployments/oidc-in-azure). |
| Cloudflare zone owner | Production | Confirm the zone ID and subdomain label in the [production values](../../infra/envs/prod/variables.auto.tfvars). Terraform reads the domain name from that zone. Provide a token scoped to the zone with access to read its details and manage DNS records and the dynamic redirect ruleset. Coordinate ownership if the zone already has a redirect ruleset. Review the production plan before it is applied. [Cloudflare Single Redirects](https://developers.cloudflare.com/rules/url-forwarding/single-redirects/). |

## GitHub configuration

The repository maintainer configures four GitHub environments using **Selected branches and tags**. Disable administrator bypass for all four.

| Environment | Allowed refs | Approval |
| --- | --- | --- |
| `staging-plan` | Branch `main`, branch pattern `refs/pull/*/merge` | None |
| `prod-plan` | Branch `main`, branch pattern `refs/pull/*/merge` | None |
| `staging` | Branch `main`, tag pattern `v*` | No environment review; teardown requires the issue approval below |
| `prod` | Tag pattern `v*` only | Required reviewer; the sole maintainer can approve their own run temporarily |

Enable **Prevent self-review** on `prod` when another eligible reviewer joins. The plan jobs use `deployment: false`, so they do not create deployment records. They do not use the release identities or secrets.

Keep GitHub Issues available for the staging teardown approval. The workflows declare `id-token: write` for Azure federation. The [staging approval job](../../.github/workflows/release-and-destroy-staging.yml) requests `issues: write` and defaults to the repository owner. Set the optional repository variable `STAGING_APPROVERS` to a comma-separated list of GitHub usernames to choose different approvers. For a repository owned by an organization, configure an individual approver with access to the repository.

| Name | Store as | Scope and source |
| --- | --- | --- |
| `AZURE_TENANT_ID` | Variable | Repository scope. Microsoft Entra tenant ID used by all four environments. |
| `AZURE_SUBSCRIPTION_ID` | Variable | Repository scope. Azure subscription ID used by all four environments. |
| `AZURE_CLIENT_ID` | Variable | `staging` and `prod`. Client ID of the deployment identity federated with that environment. |
| `AZURE_PLAN_CLIENT_ID` | Variable | `staging-plan` and `prod-plan`. Client ID of a separate, least-privilege planning identity federated with that environment. Leave unset until the planning prerequisites are resolved. |
| `AZURE_POSTGRESQL_FLEXIBLE_SERVER_ADMINISTRATOR_PASSWORD` | Secret | `staging` and `prod` only. PostgreSQL administrator password for the corresponding environment. |
| `CLOUDFLARE_API_TOKEN` | Secret | `prod` only. Deployment token from the owner of the configured Cloudflare zone. |
| `CLOUDFLARE_PLAN_API_TOKEN` | Secret | `prod-plan` only. Separate zone-scoped token with read permissions for the zone, DNS records and redirect ruleset. |

The deployment workflows pass the database password to Terraform. The plan workflow uses a non-secret placeholder for the write-only, ephemeral password input; review the password version separately when rotating credentials. Terraform stores it in Key Vault and configures App Service with a reference to that secret. The App Service settings include `Database__Provider`, `Database__ConnectionString`, `Database__Username`, and `Database__Password`. The frontend receives its public API path at build time.

## Review and access controls

[Infra Check](../../.github/workflows/infra-check.yml) runs `validate` without cloud credentials, then starts the two plan jobs automatically. The `staging-plan` and `prod-plan` environments are configured but their cloud access is intentionally not provisioned yet. Both required checks must fail rather than report success without a real plan.

Before enabling cloud access, the infrastructure owner must resolve these prerequisites:

- Create separate Microsoft Entra identities and federate each with the exact repository and corresponding `-plan` environment. Do not reuse deployment identities or grant workload mutation permissions. Restrict execution to trusted contributions; do not make privileged credentials available to untrusted fork PRs.
- Secure Terraform state first. Both roots currently share a storage container and the Static Web Apps resource exposes a deployment API key in state. Prevent a PR runner from reading usable deployment tokens or another environment’s state, including historical state versions. Establish a safe planning-state access model and verify the backend's initialization and locking requirements; do not grant broad blob write access merely to make planning pass. A read-only role alone does not guarantee a safe or functioning plan.
- Decouple the desired Key Vault deployment access policy from the caller identity: the existing module uses `data.azurerm_client_config.current.object_id`, so planning with a different identity can otherwise produce misleading access-policy changes. Verify provider refresh permissions against existing resources without granting secret-value or deployment-token access. If that cannot be done safely, keep authenticated plans blocked until a trusted planning execution model is available.
- Configure the separate read-only Cloudflare token in `prod-plan`. Verify both plan jobs against their intended roots and state, including when actual resources already exist. Never copy release credentials into planning environments.

Configure the `main` ruleset to require a pull request, `Frontend Check`, `Backend Check`, `validate`, `plan (staging)` and `plan (prod)` from GitHub Actions, an up-to-date branch, and resolution of review conversations. Block force pushes and branch deletion without bypass exceptions. The single-maintainer template currently requires zero PR approvals because authors cannot approve their own pull requests. When another eligible reviewer joins, require at least one independent PR approval and approval of the most recent reviewable push. Environment approval and PR approval are separate requirements. Production release and destruction require a manual environment approval; automatic plans and staging release do not. Review plan logs without sharing credentials or state contents.

## Verify the first plan

1. Confirm the repository, environment, state key, and subscription before beginning. The [infrastructure workflow](../../.github/workflows/infra-check.yml) runs Terraform init, validate, and plan for both environments on every pull request to `main` and on relevant infrastructure pushes to `main`, never on a tag push.
2. After completing the planning prerequisites, open each job and check that Azure login, state initialization, validation, and planning succeed. Review the complete plan, including unexpected replacements or deletions. The plan jobs perform no apply.
3. For the first staging deployment, use the [release strategy](release-strategy.md). Use the review URL to verify the catalog workflow and confirm the staging destroy job succeeds. Verify production DNS and HTTPS only after a production release.
