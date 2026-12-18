# Project Template

## Introduction

Project Template is a reusable starting point for full-stack software projects. It includes a Vue frontend, an ASP.NET Core API, a PostgreSQL database, Terraform infrastructure, GitHub Actions workflows, and project documentation.

A working example gives a new developer a complete path from a browser request to a database operation and a cloud release, rather than a collection of empty folders. Movie App is that example application, not the purpose of every project made from this template. Visitors can search a shared film catalog, view movie details, and add, edit, or delete movies. The example deliberately has no sign-in; access control for a real project must follow its own requirements.

## Run locally

Clone the intended repository using GitHub’s **Code** menu and open the project folder. To run the application, you only need the .NET 10 SDK, Node.js 24 (24.12 or later), and Docker with Compose. You do not need an Azure or Cloudflare account to run Movie App on your computer.

1. Follow the [backend quick start](backend/README.md#quick-start) to start the database and API.
2. Follow the [frontend quick start](frontend/README.md#quick-start) in a second terminal and open `http://localhost:5173/movies`.

## Reuse the template

1. Follow [project management](docs/runbooks/project-management.md) to create the new repository from the approved template revision and copy the public [Project board](https://github.com/users/oskardeclerck/projects/3). Prevent inherited credentials or release workflows from launching a deployment during the first push. Configure access and protections, but do not copy existing issues or sprint dates.
2. During the initial setup, adapt project-specific identifiers, database settings, local Compose project name and `UserSecretsId`. Prepare the project's own research and backlog, then replace Movie App with the agreed application through issue branches and pull requests. Keep only the components that meet the new requirements.
3. Complete [environment setup](docs/runbooks/environment-setup.md) for the new project's own cloud resources, state, identities, GitHub environments and domain before running authenticated CI or enabling release workflows. Never initialize copied roots against the template's state. The PR plans use separate planning state and run terraform plan -input=false with normal locking. They check proposed configuration, not the current deployment state; see [planning access and state](docs/runbooks/environment-setup.md#planning-access-and-state).

## Research and architecture

The [research summary](docs/research/research.md) describes the example's requirements and links to the system diagrams, data model, and screen sketches.

| Area | Local setup and usage | Architecture |
| --- | --- | --- |
| Backend | [Backend README](backend/README.md) | [Backend architecture](backend/ARCHITECTURE.md) |
| Frontend | [Frontend README](frontend/README.md) | [Frontend architecture](frontend/ARCHITECTURE.md) |
| Infrastructure | [Infrastructure README](infra/README.md) | [Infrastructure architecture](infra/ARCHITECTURE.md) |

## Project management and releases

- [Project management](docs/runbooks/project-management.md) explains the GitHub Project board, issues, sprints, and repository protection.
- [Environment setup](docs/runbooks/environment-setup.md) explains the one-time GitHub, Azure, and Cloudflare setup.
- [Release strategy](docs/runbooks/release-strategy.md) explains how a change moves from an issue to a pull request, staging review, and production release.
- [Changelog](CHANGELOG.md) records the changes in each released Git tag.
