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

The repository maintainer creates the `staging` and `prod` environments. Both environments allow the `main` branch, the branch pattern `refs/pull/*/merge` for pull requests, and the tag pattern `v*`. Use **Selected branches and tags**. Require an independent environment reviewer before any job can access credentials, enable **Prevent self-review**, and disable administrator bypass. Configure at least two eligible collaborators/reviewers so a workflow initiator cannot be the only available approver. These protection rules apply to both planning and deployment jobs. Actual production release and destruction remain restricted to `v*` tags by the respective workflow conditions.

Keep GitHub Issues available for the staging teardown approval. The workflows declare `id-token: write` for Azure federation. The [staging approval job](../../.github/workflows/release-and-destroy-staging.yml) requests `issues: write` and defaults to the repository owner. Set the optional repository variable `STAGING_APPROVERS` to a comma-separated list of GitHub usernames to choose different approvers. For a repository owned by an organization, configure an individual approver with access to the repository.

| Name | Store as | Scope and source |
| --- | --- | --- |
| `AZURE_TENANT_ID` | Variable | Repository scope. Microsoft Entra tenant ID used by both environments. |
| `AZURE_SUBSCRIPTION_ID` | Variable | Repository scope. Azure subscription ID used by both environments. |
| `AZURE_CLIENT_ID` | Variable | Environment scope. Client ID of the Azure identity federated with that GitHub environment. |
| `AZURE_POSTGRESQL_FLEXIBLE_SERVER_ADMINISTRATOR_PASSWORD` | Secret | Environment scope. PostgreSQL administrator password for the corresponding environment. |
| `CLOUDFLARE_API_TOKEN` | Secret | Production environment. Obtain from the owner of the configured Cloudflare zone. |

The workflows pass the database password to Terraform. Terraform stores it in Key Vault and configures App Service with a reference to that secret. The App Service settings include `Database__Provider`, `Database__ConnectionString`, `Database__Username`, and `Database__Password`. The frontend receives its public API path at build time.

## Review and access controls

[Infra Check](../../.github/workflows/infra-check.yml) uses the same `staging` and `prod` environments, identities and secrets as the release workflows. The credential-free `validate` job runs first. The two plan jobs then wait for environment approval before authenticating to Azure. Approve only the exact reviewed workflow and Terraform revision from a trusted contributor; do not approve unreviewed changes or untrusted fork PRs. Although `terraform plan` does not apply changes, PR code can access deployment credentials and sensitive Terraform state once approved. GitHub environment rules do not distinguish plan from apply, so a separate planning identity/environment would be safer if this trust model changes.

Configure the `main` ruleset to require a pull request, `Frontend Check`, `Backend Check`, `validate`, `plan (staging)` and `plan (prod)` from GitHub Actions, an up-to-date branch, and resolution of review conversations. Block force pushes and branch deletion without bypass exceptions. The single-maintainer template currently requires zero PR approvals because authors cannot approve their own pull requests. When another eligible reviewer joins, require at least one independent PR approval and approval of the most recent reviewable push. Environment approval and PR approval are separate requirements. Plans and releases can wait for approval; if a workflow initiator is the sole configured reviewer, another authorized reviewer must be added before the run can proceed. Review plan logs without sharing credentials or state contents.

## Verify the first plan

1. Confirm the repository, environment, state key, and subscription before beginning. The [infrastructure workflow](../../.github/workflows/infra-check.yml) runs Terraform init, validate, and plan for both environments on every pull request to `main` and on relevant infrastructure pushes to `main`, never on a tag push.
2. Have an eligible reviewer inspect the exact candidate and approve both environment jobs. Open each environment’s job and check that Azure login, state initialization, validation, and planning succeed. Review the complete plan, including unexpected replacements or deletions. The plan jobs perform no apply.
3. For the first staging deployment, use the [release strategy](release-strategy.md). Use the review URL to verify the catalog workflow and confirm the staging destroy job succeeds. Verify production DNS and HTTPS only after a production release.
