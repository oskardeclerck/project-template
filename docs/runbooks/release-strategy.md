# Release Strategy

## Purpose

This document defines how changes move from an issue to production in this repository.

The goal of the release strategy is to:
- keep every code change traceable to an issue
- verify changes before they reach production
- review changes in staging before production
- keep documentation aligned with released behavior
- make production releases reproducible through stable tags
- make rollback possible by releasing a previous tagged version
- make production destruction possible when needed

Release work should remain small, reviewable, and easy to trace from issue to pull request to tag.

---

# Issue-Based Development Flow

All [feature](../../.github/ISSUE_TEMPLATE/feature.md) and [bug](../../.github/ISSUE_TEMPLATE/bug.md) work starts with an issue.

The normal development flow is:

1. Create a [feature](../../.github/ISSUE_TEMPLATE/feature.md) or [bug](../../.github/ISSUE_TEMPLATE/bug.md) issue.
2. Create a branch from the issue.
3. Do the work on that branch.
4. Open a pull request.
5. Wait for all required checks to pass in [Frontend Check](../../.github/workflows/frontend-check.yml), [Backend Check](../../.github/workflows/backend-check.yml), and [Infra Check](../../.github/workflows/infra-check.yml), when those workflows apply to the changed files.
6. Merge the pull request into `main`.

Avoid mixing unrelated changes into a release. Unrelated features, bug fixes, documentation updates, and maintenance work should use separate issues and pull requests.

---

# Staging Review Flow

Pull requests run the applicable checks. After merge, a push to `main` starts [Release and Destroy Staging](../../.github/workflows/release-and-destroy-staging.yml) when it changes the frontend, backend, staging Terraform root, shared Terraform modules, or the staging workflow itself.

The same workflow can also be triggered manually with `RELEASE-AND-DESTROY-STAGING` as the confirmation input.

When the workflow runs automatically, it releases the triggering `main` commit.

When the workflow runs manually, select the tag that should be released as the workflow ref.

The staging workflow creates a review issue that includes the staging environment URL.

Review the released code through that staging URL.

When staging review is complete, add the approval comment on the review issue to confirm that the staging environment may be destroyed.

The staging workflow destroys the staging environment after the approval is given.

---

# Staging Bug Flow

If a bug is found during staging review, create a new [bug issue](../../.github/ISSUE_TEMPLATE/bug.md) and fix it through the same issue-based flow.

The staging bug flow is:

1. Create a [bug issue](../../.github/ISSUE_TEMPLATE/bug.md) describing the staging problem.
2. Create a branch from that issue.
3. Fix the bug on the branch.
4. Open a pull request.
5. Wait for all required checks to pass in [Frontend Check](../../.github/workflows/frontend-check.yml), [Backend Check](../../.github/workflows/backend-check.yml), and [Infra Check](../../.github/workflows/infra-check.yml), when those workflows apply to the changed files.
6. Merge the pull request into `main`.
7. Review the updated release in staging through [Release and Destroy Staging](../../.github/workflows/release-and-destroy-staging.yml).
8. Add the approval comment on the review issue to confirm that the staging environment may be destroyed.

Do not continue the production release until staging has been reviewed successfully.

---

# Version Number Strategy

This repository uses semantic versioning in a practical way.

Use the version format `vMAJOR.MINOR.PATCH`.

Increase the `MAJOR` version for large changes, such as a redesign of the application, major architecture changes or breaking changes.

When the `MAJOR` version increases, reset `MINOR` and `PATCH` to `0`.

Increase the `MINOR` version for small changes, such as a new feature.

When the `MINOR` version increases, reset `PATCH` to `0`.

Increase the `PATCH` version for very small changes, such as bug fixes, small corrections, documentation-only release fixes, or safe maintenance changes.

When the `PATCH` version increases, only increment the patch number.

---

# Tagging Strategy

Release tags must use the format `v0.0.0`.

Tags are created only after all code and documentation changes for the version are merged into `main`.

The release tag must point to the exact commit from `main` approved in staging.

Never move or overwrite an existing release tag. Tags are release records and must stay stable after creation.

---

# Production Release Flow

After staging approval, create the new release tag on the commit of the approved staging review, even if `main` has advanced.

Then manually trigger [Release Prod](../../.github/workflows/release-prod.yml).

Select the new tag as the workflow ref.

Use `RELEASE-PROD` as the workflow confirmation input.

The workflow releases that exact tagged version to production.

The production release should always come from a tag, not from an untagged branch commit.

---

# Rollback Strategy

A previous production version can be restored by manually running [Release Prod](../../.github/workflows/release-prod.yml) again.

Select a previous stable tag as the workflow ref, for example `v1.0.0`.

Use `RELEASE-PROD` as the workflow confirmation input.

The workflow releases the exact code from that tag.

This works best when tags are stable and never moved after creation.

---

# Production Destroy Flow

Production should only be destroyed when the production environment must intentionally be removed.

Before destroying production, confirm that the production release is no longer needed and that the impact is understood.

Then manually trigger [Destroy Prod](../../.github/workflows/destroy-prod.yml).

Use `DESTROY-PROD` as the workflow confirmation input.

The workflow destroys the production infra for the current production environment.

Do not use the production destroy workflow as a rollback mechanism. Use [Release Prod](../../.github/workflows/release-prod.yml) with a previous stable tag when a previous production version should be restored.

Destroying production is a destructive operation and should be treated as a high-risk action.
