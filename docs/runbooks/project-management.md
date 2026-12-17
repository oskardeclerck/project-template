# Project management

Use this runbook to set up a new project from Project Template and organize its work in GitHub. Movie App illustrates the application structure; its requirements are not automatically part of the next project.

## Set up the repository and board

The repository contains the code, issues and pull requests. A GitHub Project is a separate planning board that shows those issues and their progress. Keeping the work in repository issues and displaying it on the board links requirements, changes and their status without maintaining two copies of the same task.

1. Create a repository using **Use this template** on [project-template](https://github.com/oskardeclerck/project-template), or seed the approved revision into a new independent repository. Select the intended owner and visibility, and keep `main` as the default branch. Templates copy files, not settings, access, credentials or work history. Before seeding, check whether organization secrets or existing runners could trigger a privileged workflow. Keep Actions or release workflows disabled during bootstrap until the new project’s own environments, identities and resource names are verified. Configure repository protections, establish the first real project issues, and enable the required CI before opening implementation PRs. Enable deployment only when the intended application and release prerequisites are ready. This prevents a copied example from modifying the source project or deploying accidentally.
2. Open the public [Project Template board](https://github.com/users/oskardeclerck/projects/3), use **Make a copy**, select the intended owner and rename the copy. Link the new repository to it and set it as the default repository. Update the board’s description and README to link to the new repository and its own project management and release runbooks. Choose the copy’s visibility separately in **Settings → Visibility** and verify that only authorized collaborators can edit it. Keep client boards private by default so internal work stays within the team; make a board public only with the owner’s approval and after checking that it contains no confidential information. The public template is empty so anyone can inspect and reuse its structure. GitHub copies views, custom fields and most board automation, but not the original repository links or collaborators. Do not copy draft items. See [GitHub's project-copy instructions](https://docs.github.com/en/issues/planning-and-tracking-with-projects/creating-projects/copying-an-existing-project).
3. Verify both views, all fields and the board automation below. Leave the template itself empty. Set the actual sprint dates and corresponding repository milestones only when planning a real project. Complete [environment setup](environment-setup.md) before the first full CI check or deployment.

## Board fields and views

| Field | How to use it |
| --- | --- |
| `Work type` | `user story`, `feature` or `bug`. Use this custom field so the template has consistent work categories regardless of the account's built-in `Type` field. |
| `Weight` | Relative effort estimate: 1, 2, 3, 5 or 8. This is a number field, so use these values by convention rather than hours. Relative estimates help compare work of different complexity without pretending that its duration is known exactly. |
| `Iteration` | The sprint in which a feature or bug is planned. The template uses a two-week duration but contains no preset sprint dates, so new projects can start on their own schedule. |
| `Status` | `Todo` means not started; `In Progress` means being worked on; `Done` means the agreed work is complete. |

| View | What it shows |
| --- | --- |
| **Product backlog** | Table of items with `Work type = user story`. Shows Title, Status, Sub-issues progress and Work type. |
| **Sprint backlog** | Board of items with `Work type = feature` or `bug`, grouped by status. Use the Iteration side panel to select the sprint. |

The Product backlog describes what users need; the Sprint backlog shows the smaller pieces of work a developer can complete. Separating them keeps the overall goals visible without crowding the sprint with parent stories.

The existing board automation adds sub-issues to the project, sets newly added issues or PRs to `Todo`, moves an issue to `In Progress` when a PR is linked to it, and marks closed items or merged PRs as `Done`. Moving an issue to `Done` also closes that issue. This keeps progress in sync with issues and PRs without requiring the same update in several places. Check these automations after copying the board. Do not mark an unfinished issue as Done merely to tidy the board.

## Plan and work on an issue

1. Discuss the requirements and acceptance criteria (what must work for the customer to accept the result). Plan Sprint 0 for research, design, setup and planning; record its actual deliverables on its repository milestone. Plan delivery sprints of about two weeks, with a matching Iteration and repository milestone, actual dates, a sprint goal and review example. A starting capacity assumption is two hours per working day per developer; adjust for the agreed availability, dependencies and review time. Do not invent dates or work for a reusable template.
2. Add the agreed work as repository issues and the appropriate `Work type`. Check the board views; uncategorized items may be hidden by their filters.

| Issue title prefix | Meaning and planning fields |
| --- | --- |
| `user story:` | Parent issue describing a user's goal, business rules and acceptance examples. Add to Product backlog; no assignee, Weight, Iteration or branch. |
| `feature:` | One implementable change, a sub-issue of its parent story, with a Definition Of Done and relevant dependencies. Assign an owner, Weight, Iteration and matching sprint milestone; create a linked branch when starting. |
| `bug:` | A separate issue describing expected and observed behavior, reproduction details and a Definition Of Done. Assign an owner, Weight, Iteration and matching sprint milestone; create a linked branch when starting. |

3. Use a single execution issue per branch. Create a branch from its **Development** section. Update its status to `In Progress` when starting. Follow [release strategy](release-strategy.md) for local checks, PR and review. A linked PR can close the execution issue when merged. Close a parent story only after its agreed outcome is met. Board `Done` is not production approval or separate client acceptance: record sprint review feedback and the acceptance decision separately. Initial project bootstrap and standalone documentation-only release preparation need no fabricated feature or bug; use the approved seed or normal protected PR.

For example, the Movie App story “find a film by part of its title” might be split into an API search feature and a frontend search feature. This is an example, not a pre-created issue or sprint in the template.

## Repository protection

The repository owner configures **Settings → Rulesets** and verifies the settings on a pull request. The template uses an active `Protect main` ruleset for the default branch:

- Require a pull request and block force pushes and deletion of `main`. No bypass exceptions should be granted. This protects the shared baseline against changes that bypass the PR checks, or rewritten or deleted history.
- Require the branch to be up to date and all review conversations resolved before merging; require extra approval for unattributed changes where supported. This checks changes against the latest baseline and prevents merging with unresolved review feedback.
- Require the five GitHub Actions checks: `Frontend Check`, `Backend Check`, `validate`, `plan (staging)` and `plan (prod)`. See [the CI check overview](release-strategy.md#automatic-checks) for when they run and what they do. Requiring all five prevents a change from being merged when a part of the application or its infrastructure has not passed CI.
- While the sole maintainer works alone, the independent PR approval count is zero because authors cannot approve their own PRs. Still review the diff before merging. Independent review gives another developer a chance to spot mistakes or security issues that automated checks cannot detect. When another eligible reviewer joins, require at least one independent approval, dismiss stale approvals after changes, and require approval of the latest reviewable push.

The template allows merge commits, squash merging and rebase merging, disables auto-merge, and automatically deletes merged head branches. Choose authorized merge settings for each destination. Enable Issues and Projects and keep unused Wiki and Discussions disabled. Check plan support for required checks and environment reviewers; do not remove protections just because a destination lacks a feature.

Protect release tags matching `v*` against updates, force pushes and deletion. Restrict creation of those tags to authorized release maintainers. Only tag a reviewed commit from `main`. A fixed tag identifies the exact reviewed version, so a release or rollback cannot silently refer to different source code.

Configure GitHub Actions with the smallest necessary permissions:

- Set the default workflow token to read-only and keep Actions’ ability to create or approve PRs disabled. This reduces what a compromised workflow could change. Individual jobs request extra permissions only for a specific task, such as OIDC login. The native staging approval job needs no repository token permissions.
- Require approval for all external contributors’ workflow runs. Allow GitHub-created actions plus only verified external actions consumed by the repository (currently Azure/login, Azure/static-web-apps-deploy, Azure/webapps-deploy and hashicorp/setup-terraform at the exact SHAs in the workflows). Remove obsolete entries when an action is removed and coordinate changes to the allowlist with new pinned versions. Workflows execute code, so these controls limit which external contributions and dependencies can run.
- Pin every `uses:` reference to a full commit SHA (an exact Git revision), as the workflow files do. Unlike a version tag, this cannot be moved to another revision. The repository-wide full SHA requirement is enabled on the template. For a new repository verify all workflows on `main` are pinned and accepted by the allowlist before turning it on. Older release tags using unpinned actions cannot run under this policy; use a reviewed pinned recovery revision rather than weakening the rule. [GitHub Actions security guidance](https://docs.github.com/en/actions/security-for-github-actions/security-guides/security-hardening-for-github-actions).
- Use `persist-credentials: false`, as the workflows do, to avoid retaining checkout credentials for subsequent Git commands that do not need them. [Checkout action](https://github.com/actions/checkout).

Keep secret scanning, push protection, dependency alerts, and private vulnerability reporting enabled where available. They help identify leaked credentials and vulnerable dependencies, prevent known secret leaks, and give people a way to report security issues privately. The reusable template does not enable scheduled CodeQL scans to avoid automatic recurring runs in an idle example; evaluate and configure code scanning for each actual project. Review access to secrets and environments using [environment setup](environment-setup.md). Never commit credentials.

A successful PR check is evidence for a specific code revision, not a production deployment approval. The environment and release approval rules are described in the linked runbooks.
