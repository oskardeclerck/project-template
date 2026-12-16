# Infrastructure

## Quick start

1. Install the Terraform version declared in the selected root, [staging](envs/staging/versions.tf) or [production](envs/prod/versions.tf). GitHub Actions uses Terraform 1.17.2.
2. Ask the repository and Azure owners to complete the [environment setup](../docs/runbooks/environment-setup.md) for the intended root. Confirm the subscription and verify access to the matching state key before running Terraform.
3. Review both authenticated plans before merging the pull request in [Infra Check](../.github/workflows/infra-check.yml). Use the [release strategy](../docs/runbooks/release-strategy.md) for deployment.

## Configuration

`envs/staging` and `envs/prod` are separate Terraform roots. Each root defines its remote state, providers, environment values, and module wiring. Commit each root’s provider lock file when updating providers. [Environment setup](../docs/runbooks/environment-setup.md) lists the GitHub variables, secrets, and Azure prerequisites.

## Checks

From the repository root, run `terraform fmt -check -recursive infra`. [Infra Check](../.github/workflows/infra-check.yml) checks formatting and initializes and validates both roots without cloud credentials on every pull request. After validation, the two protected planning jobs run for staging and production on the same pull request. All three infrastructure jobs must pass before merge. It also validates and plans both roots on pushes to `main` that change infrastructure or the workflow itself; it never runs on tag pushes. Cloud planning requires the separate plan environments described in the environment setup runbook.

## Troubleshooting

- **Terraform cannot access state.** Check the selected GitHub environment, Azure identity, and its blob data access against the backend configuration.
- **Azure reports an unregistered provider.** Ask the Azure subscription owner to verify provider registration. The Terraform provider configuration disables automatic registration.
- **The production custom hostname is unavailable.** Compare the Cloudflare record and redirect with the [production root](envs/prod/main.tf) and check the Azure Static Web Apps custom-domain status.
