# Changelog

## v1.0.0 [2026-12-18]

- Introduced a reusable full-stack project template with Vue 3, TypeScript, ASP.NET Core/.NET 10, Clean Architecture, and PostgreSQL.
- Included Movie App as a working example with searchable, paginated movie browsing, details, and create, edit, and delete functionality.
- Added local development with Docker Compose and reusable Terraform infrastructure for Azure and Cloudflare.
- Established five required pull request checks, automatic staging deployment with approved teardown, tag-based production release and production teardown from `main`, both using manual dispatch and typed confirmation.
- Simplified Terraform PR plans to use isolated planning state and normal state locking while keeping workload access read-only and deployment state separate. Aligned infrastructure and release documentation with this workflow.
- Included project research, architecture guides, and runbooks for repository and project board setup, environment configuration, development, and releases.
