# Environment setup

This is the one-time setup for infrastructure checks and hosted releases. You do not need cloud access for local development; follow the [backend](../../backend/README.md#quick-start) and [frontend](../../frontend/README.md#quick-start) quick starts instead.

The repository owner coordinates setup with the Azure subscription owner and the Cloudflare zone owner. They can be the same person. Do not copy credentials or state from another project. See [project management](project-management.md) for the repository and board settings.

## Understand the environments

An environment in GitHub is a named group of variables, secrets and access rules. It can also be used purely as an approval gate without giving a job cloud credentials. The Terraform roots describe the actual resources to build. Planning and deployment use different credentials even when they examine the same root. This lets automatic checks run on proposed code without granting that code the permissions needed to create, change or remove live resources.

| GitHub environment | Terraform root | Purpose |
| --- | --- | --- |
| `staging-plan` | `infra/envs/staging` | Automatically check the proposed staging infrastructure; read-only. |
| `prod-plan` | `infra/envs/prod` | Automatically check the proposed production infrastructure; read-only. |
| `staging` | `infra/envs/staging` | Deploy a temporary review environment and destroy it after review. |
| `staging-destroy` | None | Require manual approval before the separate staging destroy job can start. |
| `prod` | `infra/envs/prod` | Deploy production from a selected release tag without a second approval. |
| `prod-destroy` | Recorded production revision | Destroy the deployed production environment after manual approval. |

## Azure prerequisites

Terraform is the tool that describes and manages cloud resources. A Terraform root is a directory containing a complete configuration. State is Terraform's record of the resources it manages, stored in a private Azure Blob Storage container so releases share the same record, even when they run on different GitHub-hosted machines.

The Azure subscription administrator prepares the following **before** the first check or release. The application resources themselves are created by Terraform, not by these setup steps. Separate workload groups keep staging and production resources independently manageable; the shared state group stays outside both so teardown does not remove Terraform's record of resources.

1. Create the staging and production workload resource groups and a shared state resource group in the intended subscription. Both template roots use Azure West Europe (`westeurope`). Check the resource group, location and resource names in the [staging values](../../infra/envs/staging/variables.auto.tfvars) and [production values](../../infra/envs/prod/variables.auto.tfvars). For a new project, change those values before running any cloud job.
2. In the shared group, create the state storage account and private blob container for deployments. Match the names and keys in the [staging backend](../../infra/envs/staging/backend.tf) and [production backend](../../infra/envs/prod/backend.tf). The template uses one private `tfstate` container with separate `staging.tfstate` and `prod.tfstate` keys. Separate keys keep the two environments’ resource records apart; they do not enforce permissions within the shared container. Both deployment identities have container-scoped data Contributor access, so either can access both blobs. If stronger isolation is required, agree on separate deployment containers and update both backends and roles together. Disable shared-key access for the template storage account; use Microsoft Entra authentication so access is decided by identity and assigned roles rather than an account-wide storage key. Do not upload existing live state to a planning container. The state administrator verifies the intended storage account, container and keys. [Azure backend authentication](https://developer.hashicorp.com/terraform/language/backend/azurerm).
3. Register the Azure resource provider namespaces required by the modules, including `Microsoft.Web`, `Microsoft.Network`, `Microsoft.DBforPostgreSQL`, `Microsoft.KeyVault` and `Microsoft.ManagedIdentity`. Confirm that they are registered in the subscription; the Terraform providers do not auto-register them. Provider registration is a subscription-level setup task, so the workload identities do not need broader subscription access for it. Confirm project-specific quotas, billing and required resource names before allowing a release.

### Azure identities

A Microsoft Entra app registration identifies a workload. Its service principal is the identity that receives Azure permissions. GitHub authenticates with OpenID Connect (OIDC), which exchanges a GitHub identity token for temporary Azure access without a stored client secret. There is no long-lived Azure password for GitHub to store or rotate.

In **Microsoft Entra ID → App registrations**, the Azure identity administrator creates four separate app registrations (two deployment identities and two plan identities). For each, configure a GitHub federated credential that matches the actual repository and exact GitHub environment. Use the actual subject format for that repository, including GitHub owner/repository identifiers if its subject uses them. Do not reuse the template's federation in a copied repository. Use the same OIDC method for all four. Add a second federated credential to the production deployment app for the exact `prod-destroy` environment subject (in addition to `prod`). This uses the same production service principal and existing roles, so the matching Terraform configuration and Key Vault policy remain consistent; it does not grant PR code production access. Separate staging, production and planning identities let the owner scope access by workload group and revoke individual identities; the two production operations deliberately share one principal behind distinct environment rules. State permissions also depend on the assigned container scopes; the two deployment identities share the `tfstate` container, while the two plan identities each have access only to their respective planning container. [GitHub OIDC in Azure](https://docs.github.com/en/actions/how-tos/secure-your-work/security-harden-deployments/oidc-in-azure).

| Identity | Required permission scope |
| --- | --- |
| Staging deployment | `Contributor` on its staging workload group and `Storage Blob Data Contributor` on the deployment state container. |
| Production deployment | `Contributor` on its production workload group and `Storage Blob Data Contributor` on the deployment state container. |
| `project-template-gha-staging-plan` | `Reader` on the staging workload group and `Storage Blob Data Reader` on `tfplan-staging` only. |
| `project-template-gha-prod-plan` | `Reader` on the production workload group and `Storage Blob Data Reader` on `tfplan-prod` only. |

Grant the deployment identities only the permissions the infrastructure and deployment steps need; do not grant subscription-wide write access. For the planning identities, do not add workload mutation permissions, state write permissions or access to the deployment state's current or historical blobs. Use a project-specific identity name for each copied project. Verify the app registrations, their federated credentials and their assigned roles at the exact resource group or container scope in **Access control (IAM)**. [Container-scoped blob permissions](https://learn.microsoft.com/azure/storage/common/storage-auth-aad-rbac-cli).

## Production release record

Release Prod maintains `prod-release.json` as a separate non-secret metadata blob inside the private `tfstate` container. It records the selected tag, commit SHA, Terraform version and operation status. No manual seed is needed: the workflow creates the record before the first production apply. Destroy Prod only uses a completed record to find the matching release, even if `main` has changed or old workflow runs have been removed. The record is not a substitute for Terraform state or a backup. It inherits the existing shared deployment container’s access scope; planning identities cannot read it. Preserve it alongside the deployment state and use the [release strategy](release-strategy.md#decommission-production) for interrupted operations.

## Planning access and state

`terraform validate` checks the configuration syntax and references. `terraform plan` calculates proposed changes. `terraform apply` changes the infrastructure, and `terraform destroy` removes it. CI runs validate and plan only.

**Important: the current template uses empty-state planning, not live-state planning.** Its workload resource groups are intended to be empty when checked. The actual deployment state can contain deployment tokens, including in its historical versions. Giving PR code read access to that state would expose sensitive data even without an Azure write role.

For this empty template, the state administrator prepares two separate private containers in the project's state storage account:

| Container | Required state blob | Access for plan identity |
| --- | --- | --- |
| `tfplan-staging` | `staging.tfstate` | Storage Blob Data Reader |
| `tfplan-prod` | `prod.tfstate` | Storage Blob Data Reader |

1. Check that the corresponding workload resource group is empty. Create each private planning container. In an already configured template, verify the existing containers rather than recreate them.
2. Seed each container with a verified-empty Terraform state (state format version 4, separate unique lineage UUID, no resources and no outputs). Use a new empty snapshot, never a copy of a populated deployment state or its historical versions. The authorized state administrator can upload the files using Microsoft Entra authentication with temporary container-scoped `Storage Blob Data Contributor` access if needed. Remove any temporary grant immediately after upload and verify that the plan identity has only the Reader role. Preserve normal locking for the deployment state.
   An empty file for this template has the following structure. Replace the lineage with a newly generated UUID for **each** file; use the Terraform version declared in the corresponding root. For this template, that is 1.17.2. Upload only if the expected blob does not already exist. Never overwrite an existing deployment state.

   ```json
   {
     "version": 4,
     "terraform_version": "1.17.2",
     "serial": 0,
     "lineage": "<new UUID>",
     "outputs": {},
     "resources": [],
     "check_results": null
   }
   ```

3. Verify that the two blobs are present under the exact keys above and contain empty `resources` and `outputs`. The workflow overrides the backend container to `tfplan-<environment>` and uses `terraform plan -lock=false` because these snapshots are read-only and have no concurrent writers. Do not apply that unlocked configuration to a live, writable state. [Terraform state locking](https://developer.hashicorp.com/terraform/language/state/locking).

The workflow also checks that the target workload group and snapshot are empty before planning. It deliberately fails when real resources exist (including while staging is running). This safety check avoids comparing active infrastructure with an empty state; it is not drift detection, does not account for existing resources managed elsewhere, and is not a guarantee that a deployment will succeed.

**For a real project with active infrastructure:** design a trusted live-state planning model that isolates credentials and sensitive state, supports appropriate locking and enforces the same required checks. Decide, implement and verify the live-state workflow, rules, credentials and runbook before the first persistent production release. The default required plan will deliberately fail when production is active, so simply fetching a separate plan will not unblock PRs. Test equivalent required check evidence without exposing real deployment state to proposed PR code. Do not fix blocked plans by exposing deployment state to PR jobs, removing required checks, copying deployment credentials, or bypassing the empty-group check.

## Cloudflare setup

The production root manages DNS (domain-name records) and a redirect from the short hostname to the canonical hostname. The Cloudflare zone owner supplies the zone ID and agrees on the subdomain in the [production values](../../infra/envs/prod/variables.auto.tfvars). For a copied project, replace the template-specific zone and subdomain, confirm ownership of DNS and any existing redirect ruleset, and avoid managing another application’s records. The Terraform redirect module declares a zone-level ruleset, not just an isolated redirect record. If one already exists, agree who manages it and how to preserve its existing rules; do not create, import or replace it blindly.

Create two separate Cloudflare **Account API tokens**, scoped only to the intended zone; the template's plan token is `project-template-terraform-prod-plan`. Use the same account-token approach as for deployment, with less access for planning:

| Token purpose | Permissions |
| --- | --- |
| Production deployment | Zone Read, DNS Write, Dynamic URL Redirects Write. |
| Production plan | Zone Read, DNS Read, Dynamic URL Redirects Read. |

The plan token can inspect DNS and redirects without being able to change them. Limiting both tokens to one zone protects unrelated domains. Staging uses the default Azure hostname and does not need a Cloudflare token, as a temporary review site does not need a permanent custom domain. Store the production deployment token in `prod` and `prod-destroy`, and the read-only token in `prod-plan`, as GitHub environment secrets, not in this repository. Verify the permission and zone summary in Cloudflare, and rotate or revoke tokens according to the project owner's policy. [Cloudflare Single Redirects](https://developers.cloudflare.com/rules/url-forwarding/single-redirects/).

## GitHub environments

The repository owner creates the six environments under **Settings → Environments**. Choose **Selected branches and tags**, using the following exact settings, and disable administrator bypass of protection rules:

| Environment | Allowed ref rules | Manual approval |
| --- | --- | --- |
| `staging-plan` | Branch pattern `refs/pull/*/merge` | None |
| `prod-plan` | Branch pattern `refs/pull/*/merge` | None |
| `staging` | Branch `main`; tag pattern `v*` | None; the workflow waits for approval in `staging-destroy` before teardown. |
| `staging-destroy` | Branch `main`; tag pattern `v*` | Required reviewer; the sole developer can approve their own run. |
| `prod` | Tag pattern `v*` only | None; manual tag dispatch with `RELEASE-PROD` is the release decision. |
| `prod-destroy` | Branch `main` only | Required reviewer; the sole developer can approve their own run. |

The `refs/pull/*/merge` rule allows GitHub's temporary PR merge reference to use the plan environments. The deployment environments exclude those references because proposed PR code must not receive deployment credentials. Staging is automatic for review convenience. Production releases are explicitly started on an immutable tag; there is no second approval. Destruction requires a separate approval because it can remove data and infrastructure. Set **Prevent self-review** off on `prod-destroy` and `staging-destroy` so the sole developer can approve these operations. The plan jobs use `deployment: false`, so they do not create deployment records; separate environments are what allow them to run without the deployment approval rules. The separate `prod-destroy` environment gives only the approved protected `main` workflow access to the production deployment credentials for teardown. Repository review rules are different; see [repository protection](project-management.md#repository-protection).

Configure **Required reviewers** on `staging-destroy` and select the sole developer as reviewer. Leave its variables and secrets empty. Verify that this environment exists and has those rules before enabling staging releases; referencing an unconfigured environment in a workflow does not automatically add approval protection. The [staging approval job](../../.github/workflows/release-and-destroy-staging.yml) has no repository token permissions and does not connect to Azure. GitHub waits for approval before starting the job, and the actual destroy job continues to use the existing `staging` environment and identity. Keeping the approval separate allows automatic deployment and explicit destruction approval without a polling action or issue. Do not set `deployment: false` on this gate: it uses GitHub's native deployment review. Protect the workflow on `main` and release tags; this is a workflow-level approval, not a separate Azure authorization for destruction. [Reviewing deployments](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/review-deployments).

Configure **Required reviewers** on `prod-destroy` too, with only the sole developer as reviewer and no administrator bypass. Set its production deployment client ID and secrets as shown below. Before disabling the reviewer on `prod` in an existing repository, first merge the new workflows, configure and verify the separate `prod-destroy` environment and federation, and ensure no existing release tags contain an older Destroy Prod workflow using `prod`. An old immutable tag with such a workflow could otherwise destroy production without the separate approval. Keep the existing protection until this migration is safe. For a fresh repository, create release tags only from reviewed commits containing the new workflow contract.

The workflows declare `id-token: write` for Azure federation. This permission allows a job to request an OIDC identity token; it does not grant Azure resource write access. Azure decides access from the identity's assigned roles.

## GitHub variables and secrets

Variables are for identifiers and other non-secret configuration; secrets are for passwords and tokens. In GitHub, set repository variables under **Settings → Secrets and variables → Actions**. Set environment-specific values inside the named environment under **Settings → Environments**. Keeping credentials at environment scope means jobs can access the credentials of their selected environment instead of sharing deployment secrets across all environments. Use the exact names below so the workflow configuration is easy to match.

| Name | Store as | Scope and source |
| --- | --- | --- |
| `AZURE_TENANT_ID` | Variable | Repository. Directory (tenant) ID from Microsoft Entra. |
| `AZURE_SUBSCRIPTION_ID` | Variable | Repository. ID of the chosen Azure subscription. |
| `AZURE_STATE_STORAGE_ACCOUNT_NAME` | Variable | Repository. Name of the shared state storage account; match the production `backend.tf`. The production workflows use it to store and read the private release record. |
| `AZURE_CLIENT_ID` | Variable | `staging`, `prod`, `prod-destroy`. Application (client) ID of the corresponding deployment app registration; `prod-destroy` uses the same ID as `prod`. |
| `AZURE_PLAN_CLIENT_ID` | Variable | `staging-plan`, `prod-plan`. Application (client) ID of the corresponding planning app registration. |
| `AZURE_DEPLOYMENT_PRINCIPAL_OBJECT_ID` | Variable | `staging-plan`, `prod-plan`. **Service principal object ID** of the matching deployment identity (find it in Enterprise applications), not the plan identity or application/client ID. |
| `AZURE_POSTGRESQL_FLEXIBLE_SERVER_ADMINISTRATOR_PASSWORD` | Secret | `staging`, `prod`, `prod-destroy`. Unique administrator password for the corresponding PostgreSQL server; `prod-destroy` uses the current production value. |
| `CLOUDFLARE_API_TOKEN` | Secret | `prod`, `prod-destroy`. The zone-scoped deployment token. |
| `CLOUDFLARE_PLAN_API_TOKEN` | Secret | `prod-plan`. The separate read-only zone token. |

The plan uses a non-secret placeholder for the write-only database password input (a value Terraform does not retain as ordinary state). This lets Terraform evaluate the configuration without giving PR code the real database password. The supplied deployment service principal object ID ensures that the intended Key Vault access policy targets the deployment identity instead of the read-only plan identity. The deployment workflows use their own authenticated identities and actual database passwords. Review the password version separately when rotating credentials.

During release, Terraform stores the database password in Key Vault and configures App Service with a reference to it. The sample API uses its database administrator login for startup migrations and queries. For a real application, decide how to separate runtime access from schema migration permission and grant the smallest necessary permissions. The App Service settings include `Database__Provider`, `Database__ConnectionString`, `Database__Username` and `Database__Password`. The frontend receives its public API path at build time. Never make deployment credentials available to plan jobs or untrusted PR code, even when contributing to a public repository.

## Readiness at a glance

- **Local development:** requires the local tooling and setup instructions only, not cloud credentials.
- **Authenticated CI:** requires repository protection, the six environments, verified identities, state and tokens. All five PR checks must actually pass.
- **Ongoing production:** requires the accepted application, review and release protections, real live-state plan architecture as above, and approved data, access and recovery decisions. A configured environment or an empty-state plan is not evidence that a real deployment succeeded.

## Verify the first plan

1. Check the repository ownership, six environments, subscription, state keys, role assignments, variables and secret names. In GitHub, open a pull request against `main` and verify all five [automatic checks](release-strategy.md#automatic-checks).
2. Inspect both Infra Check plan jobs. Azure login, Terraform init, validation and planning must all succeed without manual approval. Read the plan and investigate unexpected changes. For the empty template, a plan proposes creating resources; it does not apply them. If a job fails, consult [infrastructure troubleshooting](../../infra/README.md#troubleshooting) rather than giving it deployment access.
3. When a staging release is appropriate, follow [release strategy](release-strategy.md#review-a-candidate-in-staging) and verify teardown after review. Check production DNS and HTTPS only after an authorized production release. The initial template's empty-state checks must not be interpreted as validation of a running environment.
