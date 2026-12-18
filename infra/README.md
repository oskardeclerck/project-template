# Infrastructure

Terraform describes the Azure resources that host the Movie App example and the Cloudflare records used for its production domain. The configuration is reusable, but its resource names and state are project-specific.

## Quick start

1. Install Terraform 1.17.2, the version used in GitHub Actions. See the [staging](envs/staging/versions.tf) and [production](envs/prod/versions.tf) version constraints.
2. Run the credential-free local checks below. These do not connect to the deployment state or create cloud resources.
3. For authenticated plans or deployments, ask the repository and Azure owners to complete [environment setup](../docs/runbooks/environment-setup.md) for the intended project. Use a PR to trigger the full CI check and [release strategy](../docs/runbooks/release-strategy.md) for deployments and teardown. Release Prod uses a version tag; Destroy Prod uses `main` and the real production state, with manual dispatch and confirmation but no additional prod environment approval. Do not initialize a copied configuration against the template's deployment state.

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

The two plan jobs authenticate with separate planning identities, initialize their own isolated planning state and run `terraform plan -input=false` with normal locking. There is no resource-group or empty-state guard in the workflow. The plans are speculative when their state is empty, including while staging or production is running; they do not track the live deployment. Real apply/destroy uses actual deployment state. See [planning access and state](../docs/runbooks/environment-setup.md#planning-access-and-state). Never grant planning jobs deployment credentials or actual deployment state access.

## Troubleshooting

- **Branch is not allowed to deploy, or a plan requests review.** Confirm the job uses the `-plan` GitHub environment with the correct ref rules, not the deployment environment. See [GitHub environments](../docs/runbooks/environment-setup.md#github-environments).
- **Terraform returns 403/404 at init or cannot acquire the state lock.** Check the identity, the `Storage Blob Data Contributor` assignment on its own planning container only and the matching state key. The default Azure Blob lock requires write/lease access to that isolated container, not the real deployment state. If another run holds the lock, wait for it to finish and retry; do not force-unlock another run.
- **A plan proposes creating resources that already exist.** The planning state is separate from the deployment state, so this is not a drift check. Investigate actual changes with a trusted real-state plan before consequential live changes; never apply the PR plan or copy live state into a planning container.
- **Azure reports an unregistered provider, or production DNS is unavailable.** Ask the Azure owner to verify provider registration; the Terraform provider configuration disables automatic registration. For domain issues, compare the DNS and redirect settings with the [production root](envs/prod/main.tf) and check the Azure Static Web Apps custom-domain status.
