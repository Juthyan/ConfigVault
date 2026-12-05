# ConfigVault

## Purpose

ConfigVault is a backend-focused project built to practice **Clean Architecture**, **Domain-Driven Design (DDD)**, and **explicit state management** using C# and .NET.

The project models a configuration versioning system where configuration changes follow a controlled lifecycle. Business rules are enforced within the domain model rather than being scattered across API endpoints or infrastructure code.

The objective is to build a small but reliable system that emphasizes **correctness, traceability, and predictable behavior** over feature count.

---

## Problem

In real-world systems, configuration changes can have a direct impact on system stability:

- Activating an unvalidated configuration can introduce operational issues.
- Uncontrolled state transitions can lead to inconsistent configurations.
- Configuration history must be preserved to support traceability and rollback.
- Concurrent changes can compromise configuration integrity.

ConfigVault addresses these concerns by enforcing explicit lifecycle rules and maintaining version history.

Example Use Case: SentinelOps

Throughout this project, SentinelOps is used as a fictional security monitoring platform.

SentinelOps manages several configuration domains, including:

sentinel.camera.health: camera health monitoring settings.

sentinel.alerts.rules: alert detection and notification rules.

sentinel.access.policies: access control policies.

sentinel.storage.retention: video archive retention settings.

ConfigVault manages the lifecycle and version history of these configurations.

For example, when a new version of sentinel.camera.health is activated, the previously active version is automatically archived, preserving the configuration history.

---

## Core Domain

### Configuration Versioning

Each configuration is identified by a `Key` and a `VersionNumber`.

The configuration content is stored as a JSON object, allowing the system to manage configuration data without coupling the domain model to a specific JSON schema.

### Configuration Lifecycle

A configuration version follows the following lifecycle:

```text
                 ┌──────────┐
                 │  Draft   │
                 └────┬─────┘
                      │
             ┌────────┴────────┐
             ▼                 ▼
        ┌──────────┐      ┌──────────┐
        │ Approved │      │ Rejected │
        └────┬─────┘      └──────────┘
             │
             ▼
        ┌──────────┐
        │  Active  │
        └────┬─────┘
             │
             ▼
        ┌──────────┐
        │ Archived │
        └──────────┘
```

Domain rules include:

- A configuration version starts as `Draft`.
- Only a `Draft` version can be approved.
- Only an `Approved` version can be activated.
- A `Draft` or `Approved` version can be rejected.
- Only an `Active` version can be archived.
- Only one version per configuration `Key` can be active at a time.
- Only one pending version (`Draft` or `Approved`) can exist per `Key`.

Invalid state transitions are explicitly rejected by the domain model.

---

## Architecture

The project follows a layered architecture inspired by Clean Architecture and DDD.

```text
ConfigVault
│
├── ConfigVault.Domain
│   ├── ConfigVersion
│   ├── ConfigStatus
│   └── DomainException
│
├── ConfigVault.Application
│   ├── Commands
│   ├── Handlers
│   └── Repository Interfaces
│
├── ConfigVault.Infrastructure
│   ├── Persistence
│   └── Repositories
│
└── ConfigVault.API
    └── HTTP Endpoints
```

Responsibilities are separated by layer:

- **Domain:** business rules, configuration lifecycle, and invariants.
- **Application:** use cases and orchestration of domain operations.
- **Infrastructure:** persistence and external technical concerns.
- **API:** HTTP interface and request handling.

The domain layer has no dependency on the API or infrastructure.

---

## Persistence

ConfigVault uses **Entity Framework Core** with **SQLite** for relational persistence.

The persistence layer includes:

- `ConfigVaultDbContext` for database access and entity mapping.
- `IConfigVersionRepository` as the persistence abstraction.
- `EfCoreConfigVersionRepository` as the EF Core implementation.
- Database migrations to manage schema evolution.

The domain model is persisted directly, while business rules remain independent of EF Core.

The persistence layer is designed to support configuration versioning and lifecycle operations without introducing unnecessary infrastructure complexity.

---

## Application Layer

Application handlers implement the main configuration use cases:

- Create a configuration draft.
- Approve a configuration version.
- Activate an approved configuration version.

Handlers coordinate repository access, domain operations, logging, and cancellation.

Time-dependent operations use the .NET `TimeProvider` abstraction to make timestamps explicit and improve testability.

---

## API Usage

The API exposes HTTP endpoints for configuration lifecycle operations.

### Create a configuration draft

```http
POST /config-versions/draft
```

Creates a new configuration version in `Draft` state.

### Approve a configuration version

```http
POST /config-versions/{id}/approve
```

Transitions a `Draft` version to `Approved`.

### Activate a configuration version

```http
POST /config-versions/{id}/activate
```

Transitions an `Approved` version to `Active`.

### Retrieve a configuration version

```http
GET /config-versions/{id}
```

Retrieves a configuration version by its identifier.

*Exact request payloads and response contracts may evolve as the API develops.*

---

## Error Handling

Business rule violations are represented by domain exceptions.

Examples include:

- Attempting to activate a version that has not been approved.
- Attempting an invalid lifecycle transition.
- Providing invalid configuration content.
- Referencing an unknown configuration identifier.

Domain exceptions are translated into appropriate HTTP responses by the API layer.

The objective is to provide predictable failures instead of silent or implicit behavior.

---

## Testing

The project uses **xUnit** to test domain behavior and application use cases.

Testing focuses on:

- Valid and invalid lifecycle transitions.
- Domain invariant enforcement.
- Configuration content validation.
- Application handler behavior.
- Persistence behavior as the EF Core implementation evolves.

The goal is to validate behavior and correctness rather than maximize test count.

---

## Planned Improvements

The next development steps focus on completing the configuration lifecycle and strengthening persistence integrity:

- Complete the activation workflow, including archiving the previously active version.
- Implement configuration rejection.
- Enforce unique database constraints for active and pending versions.
- Add integration tests for persistence and lifecycle workflows.
- Improve configuration traceability and observability.
- Build a lightweight React interface for configuration management and JSON editing.

---

## Project Status

<text>**In progress**</text>

The core domain model and initial persistence implementation are in place.

Current development focuses on completing lifecycle operations, ensuring database integrity, and validating the application through integration tests.

The project deliberately prioritizes architectural correctness and a clear separation of responsibilities over premature feature expansion.