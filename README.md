# Movie App

## Introduction

Movie App is a shared film catalog. Visitors can search for a movie by title and view its synopsis, genre, running time, and release date. The catalog also supports adding, editing, and deleting movies.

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
