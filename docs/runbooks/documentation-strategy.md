# Documentation Strategy

## Purpose

This document defines how documentation is structured, maintained, and updated inside this repository.

The goal of the documentation system is to:
- keep documentation predictable and easy to navigate
- separate long-term architecture knowledge from operational instructions
- avoid duplicated or conflicting information
- keep documentation maintainable over time
- ensure documentation updates stay safe and scoped

Documentation should remain concise, accurate, and closely aligned with the actual implementation.

---

# Documentation Structure

## Root Documentation

### `README.md`

The root `README.md` is the main entry point of the repository.

It should give a high-level overview of the project and help contributors quickly find the correct documentation.

The root `README.md` should remain concise and act as a navigation layer.

It should contain:

- the name of the project
- an introduction section with a short project explanation
- a link to the summarizing research documentation (`RESEARCH.md`)
- links to the files in `docs/runbooks/`
- links to important code-level documentation, such as `README.md` and `ARCHITECTURE.md` files in the code areas

The root `README.md` should not contain:

- large architecture explanations
- detailed setup instructions
- duplicated content from other documentation files

---

# Changelog

## `CHANGELOG.md`

The `CHANGELOG.md` contains the timeline of the repository.

It should summarize relevant changes that are useful for contributors to understand what changed over time.

The `CHANGELOG.md` should always remain concise and easy to read, without becoming a detailed technical manual.

It should contain:

- one entry for each created tag
- the tag number as the entry heading with its creation date in brackets
- a list of all relevant changes since the previous created tag

The root `CHANGELOG.md` should not contain:

- detailed architecture explanations
- changes that are not reflected in the repository

---

# Research Documentation

## `docs/research/`

The `docs/research/` directory contains research and planning documentation.

This directory represents long-term project knowledge and planning.

---

# Runbooks

## `docs/runbooks/`

The `docs/runbooks/` directory contains operational procedures and maintenance instructions.

Runbooks explain how to perform operational tasks safely and consistently.

---

# Code Documentation

Code documentation lives close to the code it describes.

Each code area must contain:
- `README.md`
- `ARCHITECTURE.md`

They may contain additional files when useful.

The `README.md` files explain the usage of a code area and should be always consistent with each other. They should help contributors quickly set up and use the code locally, run tests, and troubleshoot common problems.

They should contain:

- the name of the code area
- a quick start section with the local setup explained in at most three steps
- a configuration section explaining the environment variables needed to run the project locally
- a tests section explaining how to run tests locally, but only when that code area has tests
- a troubleshooting section covering one to four common problems and how to solve them

They should not contain:

- detailed architecture explanations
- duplicated content from other documentation files

They may contain additional sections when useful.

The `ARCHITECTURE.md` files explain how a code area is structured and why it is structured that way. They should help contributors understand the code.

They should contain:

- large architecture explanations

They should not contain:

- detailed setup instructions
- duplicated content from other documentation files