# Release strategy

Use this runbook to take a change from a GitHub issue to a production release. The repository owner first completes [project management](project-management.md) and [environment setup](environment-setup.md).

The intended path is: **Issue → feature branch → pull request → checks and review → merge to main → temporary staging review → tag → manual production release.**

## From issue to pull request

1. For a feature or bug, select its issue in the Sprint backlog and create a branch from `main` using its **Development** section. Check out the branch, make the change, and update the documentation it affects. Standalone documentation or changelog changes can use a documentation branch without inventing an issue. They still require the same PR checks and review.
2. Run the relevant [backend tests](../../backend/README.md#tests), [frontend checks](../../frontend/README.md#checks), and [infrastructure checks](../../infra/README.md#checks). For user-facing changes, also try the affected flow locally.
3. Push your branch, open a pull request (PR) against `main` and link its execution issue if applicable, for example with `Closes #<issue number>` when this PR completes it. A PR is a request to merge proposed changes; it is not itself a deployment. Review the diff, resolve comments, and wait for all required checks below. Follow the [repository protection rules](project-management.md#repository-protection) before merging.

## Automatic checks

GitHub Actions runs CI (continuous integration) to catch problems before merging. These are the required job names and their purpose:

| Workflow | Required check | What it does |
| --- | --- | --- |
| [Frontend Check](../../.github/workflows/frontend-check.yml) | `Frontend Check` | Installs npm dependencies, runs linting (code checks), type checking and builds the frontend. |
| [Backend Check](../../.github/workflows/backend-check.yml) | `Backend Check` | Restores .NET dependencies, builds the API and runs the unit tests. |
| [Infra Check](../../.github/workflows/infra-check.yml) | `validate` | Checks Terraform formatting and validates both configurations without cloud credentials. |
| Infra Check | `plan (staging)` | After validation, computes the proposed staging resources with the read-only staging plan identity. |
| Infra Check | `plan (prod)` | After validation, computes the proposed production resources with the read-only production plan identity and Cloudflare read token. |

| Event | Frontend Check | Backend Check | Full Infra Check |
| --- | --- | --- | --- |
| PR opened or updated against `main` | Yes | Yes | Yes |
| Push to `main` (including a merge) | No | No | No |
| A `v*` tag is pushed | No | No | No |

Every PR runs all five jobs, even for documentation-only changes. If a required workflow were skipped by a path filter, GitHub could leave its check pending and block the merge. [GitHub workflow skipping](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/skip-workflow-runs). The PR checks test GitHub’s proposed merge result, and branch protection requires the PR to be up to date with `main`. With direct pushes blocked, this makes repeating the same checks after merge unnecessary. Release tags select an already reviewed version; they do not start CI. A qualifying merge can still trigger the separate staging release workflow.

GitHub requires approval for workflow runs by external contributors. A PR from a fork may also lack the Cloudflare plan secret, so a required plan may fail even when the code is valid. Arrange a safe review and run reviewed code through an authorized destination branch or approved isolated process. Do not give PRs live deployment credentials or change the workflow to run untrusted code with elevated access simply to make a check pass.

Terraform validation runs first to catch configuration problems before connecting to cloud services. Both plans are needed because the staging and production roots have different configurations, even though they reuse modules. The `plan` jobs run automatically in the separate `staging-plan` and `prod-plan` environments; they do not deploy anything or request approval. For this empty template, they compare the desired configuration against isolated empty state snapshots. See [planning access and state](environment-setup.md#planning-access-and-state) before using or adapting these checks for a project with actual infrastructure.

## Review a candidate in staging

Staging is a temporary hosted copy of the application for checking the result with stakeholders. Local tests cannot show every aspect of a hosted application, such as the connection between Azure services. Staging lets people review that result without affecting production users or data.

1. A qualifying push to `main` starts [Release and Destroy Staging](../../.github/workflows/release-and-destroy-staging.yml) automatically. It triggers on changes to the staging workflow, backend, frontend, staging Terraform root or shared modules, excluding Markdown-only changes in those areas. For a manual run, choose the intended `v*` tag in **Run workflow** and enter `RELEASE-AND-DESTROY-STAGING`.
2. The workflow builds the application, applies the staging Terraform configuration and deploys the backend and frontend. No staging environment approval is required, so the reviewed change becomes available for testing without a separate manual deployment step. After successful deployment, the workflow run's **Summary** contains a **Review staging** section with the Azure Static Web Apps URL, the deployed commit SHA (its exact Git revision) and instructions for approving cleanup. The workflow writes this information to GitHub's built-in `GITHUB_STEP_SUMMARY` file so the reviewer can find it without searching the logs. The `approve-destroy-staging` job waits for a GitHub environment review. Open the URL, test the agreed acceptance criteria and record the result. For Movie App, search for `spirited`, open *Spirited Away*, and, where relevant, create, update and delete a disposable movie.
3. When the review is finished and the environment can safely be removed, open the same run in **Actions**, select **Review deployments**, choose `staging-destroy` and select **Approve and deploy**. Although GitHub calls this a deployment review, the approval job itself does not change any Azure resources. After approval, its **Destroy staging approved** step confirms the approval in the log and the following `destroy-staging` job runs. This approves destruction, not production release. The approval keeps the review URL available until testing is finished; destroying the temporary resources afterward avoids paying for an idle review environment. Verify that the destroy job succeeded and the staging resources have been removed. Record acceptance of the candidate separately; if the review found a defect, file a linked issue and review the fix.

The five successful PR checks are the merge gate. After a qualifying merge, the separate staging workflow deploys the reviewed code; CI does not run again. In the empty template, staging must be destroyed before the next PR’s staging plan can pass against its empty snapshot. If it detects live resources, finish staging review and teardown, then rerun the failed check. Do not bypass the check. For active projects, resolve this with trusted live-state planning before using the template as an ongoing release pipeline.

The staging workflow allows one running environment operation at a time through its concurrency group, so two runs cannot simultaneously deploy or destroy the same staging resources. GitHub also permits a pending run; a newer pending run may replace it. Confirm the exact deployed commit in the summary instead of assuming every merge received its own review. GitHub can wait up to 30 days for the environment approval without a runner executing the approval job. This is an upper limit, not a recommended preview lifetime: approve cleanup as soon as the review finishes because Azure resources can incur charges while they remain active. Rejection, timeout, cancellation or deployment failure can leave resources running because teardown requires a successful approval job. Follow the recovery procedure below; waiting for the approval to expire does not automatically destroy resources. [GitHub Actions limits](https://docs.github.com/en/actions/reference/limits).

### Recover interrupted staging

1. In GitHub Actions, identify the latest run that could have changed staging. Check its selected commit, last successful step, and whether a later run is active or queued. Never rerun an old destroy job if a newer run may own the staging resources.
2. Ask the infrastructure maintainer to review the matching deployment state and Azure resource group if apply may have started. If the candidate still needs review, rerun affected failed jobs when their prerequisites and deployment outputs remain valid. Otherwise review the same commit in a fresh staging run.
3. If resources remain and review is finished, coordinate cleanup with the infrastructure maintainer. With no competing run, inspect a destroy plan using the matching staging configuration, deployment identity and actual state (never the planning snapshot). After approval, complete cleanup and verify that the managed staging resources are gone. The workload resource group and shared state storage are bootstrap resources and remain in place.

## Tag and release production

Production is the live environment. Only `v*` tags can use its deployment credentials. Creating a tag alone does not run CI or deploy anything. Selecting a fixed tag instead of the moving `main` branch makes it clear which version is being released. Manually selecting a tag and typing the confirmation keeps the release an explicit decision rather than a side effect of a push. No extra environment approval is required for release; production destruction has its own approval. Before the first persistent production release, implement and verify the [trusted live-state planning model](environment-setup.md#planning-access-and-state) with equivalent required check evidence. The template’s empty-state production check deliberately fails once real resources exist, blocking future merges. A one-off trusted plan is not a solution to that ongoing merge gate.

1. Select the accepted commit from `main` and have the authorized release maintainer create an annotated `vMAJOR.MINOR.PATCH` tag at that exact commit. Use a major version for breaking changes, a minor version for backward-compatible features, and a patch for fixes. Push the tag; never move or reuse a published tag.
2. Review the successful production plan from the PR introducing the candidate. Verify that the tagged source matches the reviewed changes. The empty-template plan is speculative, not a saved plan applied by the deployment. If production is already populated, obtain a trusted live-state plan and review database and infrastructure changes before dispatch. Verify the backend settings at the tag, especially for older revisions. The release recomputes infrastructure changes during apply using the actual deployment state.
3. In **Actions → Release Prod → Run workflow**, select that tag and enter `RELEASE-PROD`. The [workflow](../../.github/workflows/release-prod.yml) uses the tag-only `prod` environment without another approval. Before applying Terraform, it verifies the state backend and records the intended tag, commit and Terraform version in the private storage account. It marks the release complete only after both applications deploy successfully.
4. Check the workflow's result, open the canonical URL over HTTPS, verify the short-hostname redirect, and test the relevant application flow. Record the version and actual tag date in the [changelog](../../CHANGELOG.md) through a documentation PR.

## Recover a failed production release

Inspect the last successful workflow step to determine whether Terraform, the backend or the frontend was already updated. If retrying the same release, use the same tag and verify both deployments afterward.

For an application rollback (returning to older code), dispatch **Release Prod** with a previous known-good tag after reviewing that tag's Terraform state coordinates and compatibility with the current database schema. The backend applies pending migrations at startup; redeploying code does not reverse database changes. Use an agreed database recovery point when data or schema recovery is needed. [Azure PostgreSQL backup and restore](https://learn.microsoft.com/en-us/azure/postgresql/backup-restore/concepts-backup-restore).

## Decommission production

Use [Destroy Prod](../../.github/workflows/destroy-prod.yml) only when the environment is being retired. This removes managed production resources and can permanently remove application data. Verify required backups, the intended retirement and that no release is running or queued before starting.

1. Open **Actions → Destroy Prod → Run workflow** on the default `main` branch and enter `DESTROY-PROD`. Do not select a release tag yourself. Start a fresh run; reruns of old destroy jobs are blocked so an old operation cannot remove a newer release. In the run, use **Review deployments** to approve `prod-destroy`. The separate, `main`-only environment protects destructive access without requiring an extra approval for ordinary releases.
2. The workflow reads `tfstate/prod-release.json` from the private storage account. This is the release record written by Release Prod, not the Terraform state. Only a completed release is accepted. It checks out the recorded immutable tag, verifies its commit SHA, installs the recorded Terraform version and verifies the actual production backend. The tag selects the matching configuration; the actual `prod.tfstate` determines which managed resources are destroyed. It refuses to guess if the record is missing, incomplete, already destroyed or inconsistent.
3. The workflow marks destruction in progress, runs `terraform destroy` against the real production state and records completion only on success. Release and Destroy Prod share a concurrency group, so they cannot mutate production simultaneously. Verify the Terraform-managed Azure resources and Cloudflare records were removed. The shared state storage and bootstrap resource groups remain.

If a release or destroy was interrupted, production predates the release record, or infrastructure was changed outside these workflows, stop and inspect the actual state and the last configuration that may have changed it. Reconcile ownership and backups with the infrastructure maintainer and perform authorized recovery using the matching configuration and locked state. Do not manually mark an uncertain record as released to bypass the guard. If the record is missing or stale, the workflow deliberately does not choose the most recent Git tag or assume `main` matches deployed infrastructure.
