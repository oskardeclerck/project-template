# Project Template

## Introduction

Project Template is a reusable baseline for full-stack software projects. It includes a Vue frontend, an ASP.NET Core API, a PostgreSQL database, Terraform infrastructure, GitHub Actions workflows, and project documentation.

Movie App is the working reference implementation. Visitors can search a shared film catalog by title and view a movie's synopsis, genre, running time, and release date. The catalog also supports adding, editing, and deleting movies.

## Reuse the template

1. Create a new GitHub repository from this template. Copy the Project board configuration separately and link the copy to the new repository.
2. Adapt the reference implementation and its research to the new project's requirements. Reuse only the architecture, components, and infrastructure that fit the agreed scope.
3. Before initializing Terraform or running deployment workflows, replace the template-specific state settings, resource names, and domain configuration with those of the new project. Configure its own GitHub environments and deployment identities as described in [environment setup](docs/runbooks/environment-setup.md). Never initialize the copied roots against the template's state.

## Run locally

Start PostgreSQL and the API using the [backend quick start](backend/README.md#quick-start). Then start the web app using the [frontend quick start](frontend/README.md#quick-start) and open `http://localhost:5173/movies`.

## Research and architecture

The [research summary](docs/research/research.md) describes the catalog workflows and links to the system diagrams, data model, and screen sketches.

| Area | Local setup and usage | Architecture |
| --- | --- | --- |
| Backend | [Backend README](backend/README.md) | [Backend architecture](backend/ARCHITECTURE.md) |
| Frontend | [Frontend README](frontend/README.md) | [Frontend architecture](frontend/ARCHITECTURE.md) |
| Infrastructure | [Infrastructure README](infra/README.md) | [Deployment architecture](infra/ARCHITECTURE.md) |

## Release and operations

- [Environment setup](docs/runbooks/environment-setup.md) covers GitHub, Azure, and Cloudflare prerequisites.
- [Release strategy](docs/runbooks/release-strategy.md) covers pull requests, staging review, production releases, and recovery.
- [Changelog](CHANGELOG.md) records the changes in each tagged version.
