# Infrastructure

Terraform describes the Azure resources that host the Movie App example and the Cloudflare records used for its production domain. The configuration is reusable, but its resource names and state are project-specific.

## Quick start

1. Install Terraform 1.17.2, the version used in GitHub Actions. See the [staging](envs/staging/versions.tf) and [production](envs/prod/versions.tf) version constraints.
2. Run the credential-free local checks below. These do not connect to the deployment state or create cloud resources.
3. For authenticated plans or deployments, ask the repository and Azure owners to complete [environment setup](../docs/runbooks/environment-setup.md) for the intended project. Use a PR to trigger the full CI check and [release strategy](../docs/runbooks/release-strategy.md) for deployments and teardown. Release Prod uses a version tag; Destroy Prod uses `main` and the real production state, with manual approval. Do not initialize a copied configuration against the template's deployment state.

## Configuration

| Path | Purpose |
| --- | --- |
| [`envs/staging`](envs/staging) | Temporary review environment. |
| [`envs/prod`](envs/prod) | Production environment and Cloudflare domain configuration. |
| [`modules`](modules) | Shared resource definitions reused by both environments. |

Each root has its own `backend.tf` for state, `providers.tf` and `versions.tf` for cloud providers, `variables.auto.tfvars` for non-secret project-specific values, and `main.tf` for linking modules together. Commit each root's provider lockfile when updating provider versions so other developers and CI use the same provider versions. The [environment setup](../docs/runbooks/environment-setup.md#github-variables-and-secrets) lists the required credentials and where to configure them.

## Checks

From the repository root, run:

```sh
terraform fmt -check -recursive infra
terraform -chdir=infra/envs/staging init -backend=false -input=false
terraform -chdir=infra/envs/staging validate
terraform -chdir=infra/envs/prod init -backend=false -input=false
terraform -chdir=infra/envs/prod validate
```

`-backend=false` skips the remote state connection during local validation. Terraform may download provider plugins. These commands do not make a cloud plan.

[Infra Check](../.github/workflows/infra-check.yml) runs the formatting and validation checks, then automatically runs `plan (staging)` and `plan (prod)` without manual approval. All three jobs are required before merge. See [automatic checks](../docs/runbooks/release-strategy.md#automatic-checks) for the exact triggers.

The two plan jobs use separate read-only identities and empty planning snapshots. They fail if the workload group or planning snapshot contains resources, so they are suitable for the empty template, not live-state checks. For actual running infrastructure, the project owner must address [planning access and state](../docs/runbooks/environment-setup.md#planning-access-and-state). Never grant the plan jobs deployment credentials or access to actual deployment state.

## Troubleshooting

- **Branch is not allowed to deploy, or a plan requests review.** Confirm the job uses the `-plan` GitHub environment with the correct ref rules, not the deployment environment. See [GitHub environments](../docs/runbooks/environment-setup.md#github-environments).
- **Terraform returns 403/404 at init.** Check the identity, container-level Reader assignment and required planning blob. If the empty blob does not exist, Terraform may attempt to initialize it with a write/lock operation; have the state owner seed the verified-empty snapshot as documented. Do not grant the plan identity write access.
- **Planning snapshot is only valid for an empty resource group.** If the staging review is finished, complete and verify its teardown, then rerun the check. For active production or another populated environment, establish trusted live-state planning first.
- **Azure reports an unregistered provider, or production DNS is unavailable.** Ask the Azure owner to verify provider registration; the Terraform provider configuration disables automatic registration. For domain issues, compare the DNS and redirect settings with the [production root](envs/prod/main.tf) and check the Azure Static Web Apps custom-domain status.
