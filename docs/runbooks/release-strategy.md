# Release strategy

Use this procedure to take a reviewed change from a GitHub issue to a tagged production release. The repository maintainer verifies the [environment setup](environment-setup.md) before the first deployment.

## From issue to pull request

1. Create or select a GitHub issue and use its **Development** section to create a branch from `main`. Check out that branch and make the change.
2. Run the checks for the areas you changed. See the [backend tests](../../backend/README.md#tests), [frontend checks](../../frontend/README.md#checks), and [infrastructure checks](../../infra/README.md#checks). For user-facing changes, exercise the affected catalog flow locally.
3. Open a pull request against `main` and link the issue. Review the diff and wait for all three check workflows: [Backend Check](../../.github/workflows/backend-check.yml), [Frontend Check](../../.github/workflows/frontend-check.yml), and [Infra Check](../../.github/workflows/infra-check.yml). Every pull request runs these workflows, including documentation-only changes. Terraform formatting and validation run without cloud credentials. The plans start automatically using the separate `staging-plan` and `prod-plan` environments. In the empty template they read isolated, empty state snapshots and fail if the corresponding workload group is populated; active projects need the live-state planning model described in [environment setup](environment-setup.md#review-and-access-controls). Require the frontend and backend jobs, `validate`, `plan (staging)` and `plan (prod)` to succeed before merging. Resolve outstanding review conversations and follow the PR review requirements in [environment setup](environment-setup.md#review-and-access-controls) before merging. All three check workflows also run on pushes to `main` when files in their respective areas or workflow change, excluding Markdown-only changes in those areas. None run on tag pushes.

## Review a candidate in staging

1. A qualifying push to `main` runs [Release and Destroy Staging](../../.github/workflows/release-and-destroy-staging.yml) using the pushed commit. No environment approval is required for staging release. Qualifying paths include the staging workflow, backend, frontend, staging Terraform root, and shared modules. Markdown-only changes in those areas are excluded. For a manual run, choose the intended tag as the workflow ref and enter `RELEASE-AND-DESTROY-STAGING`. [GitHub manual workflow runs](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/manually-run-a-workflow).
2. After deployment, the approval job opens a GitHub issue with the commit SHA and Azure Static Web Apps URL. Open the catalog at that URL, search for `spirited`, and open *Spirited Away* to verify the frontend and linked API together. For changes to editing, create, update, and delete a disposable movie. Record the review result with the commit SHA.
3. When staging can be removed, the configured approver comments `approved` on the issue. This issue is the manual approval gate for staging destruction. Verify that the destroy job succeeds. Record acceptance of the release candidate separately. If the review uncovers a defect, file a linked issue and review the fix in staging.

The staging workflow shares one concurrency group and one staging state. The approval job uses the GitHub Actions default job timeout of 360 minutes. A timeout, cancellation, or failed deployment can leave resources running because teardown depends on a successful approval job. [GitHub Actions workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idtimeout-minutes).

### Recover interrupted staging

1. In GitHub Actions, identify the latest run that could have changed staging. Check the last successful step, the checkout SHA, and whether a later run is active or queued.
2. Review the staging state and matching Azure resource group if apply may have started. If the candidate still needs review, rerun the applicable failed jobs while their prerequisites and deployment outputs are valid. Otherwise review the same commit in a fresh staging run.
3. If resources remain and the review is finished, coordinate cleanup with the infrastructure maintainer. With no competing run, inspect a destroy plan using the matching staging configuration, identity, and state. After approval, complete cleanup and verify that the managed staging resources are gone. The existing workload resource group and shared state storage are bootstrap resources.

## Tag and release production

1. Select the reviewed commit from `main`. Choose a `vMAJOR.MINOR.PATCH` tag. Use a major version for breaking changes, a minor version for backward-compatible features, and a patch version for fixes. Create an annotated tag at the reviewed SHA and push it. Keep published tags fixed.
2. Review the successful production Terraform plan in [Infra Check](../../.github/workflows/infra-check.yml) from the pull request that introduced the tagged candidate, or the successful post-merge check for that candidate when applicable. Verify that the tagged tree matches the reviewed candidate; for a populated production environment, obtain a trusted live-state plan before dispatch. A pre-merge plan is speculative; the release recomputes the infrastructure changes when it applies. Review production infrastructure and database changes for that revision. Check the backend settings at the tag before dispatching against an older revision. The workflow initializes Terraform from the selected checkout.
3. Dispatch [Release Prod](../../.github/workflows/release-prod.yml) using the tag as the workflow ref and enter `RELEASE-PROD`. Approve the `prod` environment job according to the [environment setup](environment-setup.md#github-configuration). Check that the run used the intended tag and completed the backend and frontend deploy steps.
4. Verify the canonical URL over HTTPS, the redirect from the short hostname, and a catalog search and detail request through the deployed frontend. Record the tagged version in the [changelog](../../CHANGELOG.md) using the actual tag date.

## Recover a failed production release

Inspect the last successful workflow step to determine whether Terraform, the backend, or the frontend was already updated. If retrying the same release, use the same tag and verify both deployments afterward.

For an application rollback, dispatch **Release Prod** with a previous known-good tag after reviewing that tag’s Terraform state coordinates and compatibility with the current database schema. The backend applies pending migrations at startup. Redeploying code leaves the database at its current migration level. Use an agreed database recovery point when data or schema recovery is needed. [Azure PostgreSQL backup and restore](https://learn.microsoft.com/en-us/azure/postgresql/backup-restore/concepts-backup-restore).

## Decommission production

Use [Destroy Prod](../../.github/workflows/destroy-prod.yml) when the environment is being retired. Select the intended `v*` tag and confirm the state and resources to remove, and verify any required backups before entering `DESTROY-PROD`. Approve the `prod` environment job according to the [environment setup](environment-setup.md#github-configuration). The workflow runs Terraform destroy against the production root in the selected checkout. After it succeeds, verify the managed Azure resources and Cloudflare records were removed.
