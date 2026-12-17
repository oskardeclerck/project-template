# Project management

Use this runbook to set up a new project from Project Template and organize its work in GitHub. Movie App illustrates the application structure; its requirements are not automatically part of the next project.

## Set up the repository and board

The repository contains the code, issues and pull requests. A GitHub Project is a separate planning board that shows those issues and their progress. Keeping the work in repository issues and displaying it on the board links requirements, changes and their status without maintaining two copies of the same task.

1. Create a repository using **Use this template** on [project-template](https://github.com/oskardeclerck/project-template). Select the intended owner and visibility, and keep `main` as the default branch. The repository template copies files, not the project's existing configuration or history of work. Configure the new repository's own protections, integrations, environments and credentials.
2. Open the private [Project Template board](https://github.com/users/oskardeclerck/projects/3) (ask the template owner for access if necessary), use **Make a copy**, select the intended owner and rename the copy. Link the new repository to it and set it as the default repository. Verify that only authorized people can access the board. GitHub copies views, custom fields and most board automation, but not the original repository links or collaborators. Do not copy draft items. See [GitHub's project-copy instructions](https://docs.github.com/en/issues/planning-and-tracking-with-projects/creating-projects/copying-an-existing-project).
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
| **Product backlog** | Table of items with `Work type = user story`. Shows the story, status and sub-issue progress. |
| **Sprint backlog** | Board of items with `Work type = feature` or `bug`, grouped by status. Use the Iteration side panel to select the sprint. |

The Product backlog describes what users need; the Sprint backlog shows the smaller pieces of work a developer can complete. Separating them keeps the overall goals visible without crowding the sprint with parent stories.

The existing board automation adds sub-issues to the project, sets newly added issues or PRs to `Todo`, moves an issue to `In Progress` when a PR is linked to it, and marks closed items or merged PRs as `Done`. Moving an issue to `Done` also closes that issue. This keeps progress in sync with issues and PRs without requiring the same update in several places. Check these automations after copying the board. Do not mark an unfinished issue as Done merely to tidy the board.

## Plan and work on an issue

1. Discuss the requirements and acceptance criteria (what must work for the customer to accept the result). Add each agreed user story as a repository issue in the Product backlog.
2. Split stories into actionable feature sub-issues. Record bugs as issues too. Add them to the board, assign their work type and weight, set the intended iteration and matching sprint milestone, and assign an owner. Check that they appear in the correct view; uncategorized items may be hidden by its filter.
3. Create a branch from the issue's **Development** section and work on it. Update its status to `In Progress` when starting. Follow [release strategy](release-strategy.md) for local checks, opening the PR and reviewing the result. Close completed issues through the linked PR or board status; verify story completion against its acceptance criteria.

For example, the Movie App story “find a film by part of its title” might be split into an API search feature and a frontend search feature. This is an example, not a pre-created issue or sprint in the template.

## Repository protection

The repository owner configures **Settings → Rulesets** and verifies the settings on a pull request. The template uses an active `Protect main` ruleset for the default branch:

- Require a pull request and block force pushes and deletion of `main`. No bypass exceptions should be granted. This protects the shared baseline against changes that bypass the PR checks, or rewritten or deleted history.
- Require the branch to be up to date and all review conversations resolved before merging. This checks changes against the latest baseline and prevents merging with unresolved review feedback.
- Require the five GitHub Actions checks: `Frontend Check`, `Backend Check`, `validate`, `plan (staging)` and `plan (prod)`. See [the CI check overview](release-strategy.md#automatic-checks) for when they run and what they do. Requiring all five prevents a change from being merged when a part of the application or its infrastructure has not passed CI.
- While the sole maintainer works alone, the independent PR approval count is zero because authors cannot approve their own PRs. Still review the diff before merging. Independent review gives another developer a chance to spot mistakes or security issues that automated checks cannot detect. When another eligible reviewer joins, require at least one independent approval, dismiss stale approvals after changes, and require approval of the latest reviewable push.

Protect release tags matching `v*` against updates, force pushes and deletion. Restrict creation of those tags to authorized release maintainers. Only tag a reviewed commit from `main`. A fixed tag identifies the exact reviewed version, so a release or rollback cannot silently refer to different source code.

Configure GitHub Actions with the smallest necessary permissions:

- Set the default workflow token to read-only and keep Actions’ ability to create or approve PRs disabled. This reduces what a compromised workflow could change. Individual jobs request extra permissions only for a specific task, such as OIDC login. The native staging approval job needs no repository token permissions.
- Require approval for external contributors’ workflow runs and restrict allowed third-party actions. Workflows execute code, so these controls limit which external contributions and dependencies can run.
- Pin every `uses:` reference to a full commit SHA (an exact Git revision), as the workflow files do. Unlike a version tag, this cannot be moved to another revision. Enable the separate repository-wide SHA requirement after the pinned workflows are on `main`, so it does not block the older workflows that still use tags. Verify that the action allowlist accepts them. [GitHub Actions security guidance](https://docs.github.com/en/actions/security-for-github-actions/security-guides/security-hardening-for-github-actions).
- Use `persist-credentials: false`, as the workflows do, to avoid retaining checkout credentials for subsequent Git commands that do not need them. [Checkout action](https://github.com/actions/checkout).

Keep secret scanning, push protection, dependency alerts, and private vulnerability reporting enabled where available. They help identify leaked credentials and vulnerable dependencies, prevent known secret leaks, and give people a way to report security issues privately. The reusable template does not enable scheduled CodeQL scans to avoid automatic recurring runs in an idle example; evaluate and configure code scanning for each actual project. Review access to secrets and environments using [environment setup](environment-setup.md). Never commit credentials.

A successful PR check is evidence for a specific code revision, not a production deployment approval. The environment and release approval rules are described in the linked runbooks.
