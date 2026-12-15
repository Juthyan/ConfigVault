# ConfigVault

**ConfigVault** is a configuration versioning and management API built with C# and .NET 10.

It provides a centralized way to create, validate, approve, activate, and track configuration versions. The project focuses on backend engineering concepts such as domain modeling, state transitions, data integrity, persistence, and reliability.

## Purpose

ConfigVault aims to solve a common problem in distributed applications: managing configuration changes safely over time.

Instead of modifying configuration values directly, ConfigVault stores immutable revisions and controls how they move through their lifecycle.

The project uses **SentinelOps**, a fictional security monitoring platform, as its reference use case.

## Core Concepts

### Configuration Identity

A configuration is identified by its `Key`.

Each revision is represented by a `ConfigVersion` entity.

- `Id`: uniquely identifies a configuration version.
- `Key`: identifies the logical configuration.
- `VersionNumber`: identifies the revision number.
- `Content`: stores the configuration as JSON.

For example:

- `sentinel.camera.health`
- `sentinel.alerts.rules`
- `sentinel.access.policies`
- `sentinel.storage.retention`

### Configuration Content

Configuration content is stored as an opaque JSON string.

Validation rules include:

- Content must be valid JSON.
- The root element must be a non-empty JSON object.
- Maximum content size: 64 KB.
- Content can only be modified while the version is in Draft.

ConfigVault validates the structure but does not interpret application-specific configuration properties.

## Configuration Lifecycle

Each configuration version follows a controlled lifecycle:

```text
Draft ──────> Approved ──────> Active ──────> Archived
  │                │
  └──────> Rejected <────────┘
```

The lifecycle enforces the following rules:

- Only Draft versions can be approved.
- Only Approved versions can be activated.
- Only Active versions can be archived.
- Draft and Approved versions can be rejected.
- Only one Active version can exist for a given Key.
- Only one pending version (Draft or Approved) can exist for a given Key.
- Activating a new version archives the previous Active version.

Activation and archival of the previous version must be handled atomically.

## Version Reliability

Configuration lifecycle and operational reliability are two separate concepts.

The lifecycle describes the state of a version, while reliability represents how trustworthy that version is in production.

Each `ConfigVersion` has a reliability classification:

| Value | Description |
|---|---|
| Unknown | Reliability has not yet been evaluated. |
| Stable | The version is considered reliable. |
| Unstable | The version has demonstrated reliability issues. |

A version can be Active and Unstable, or Archived and Stable.

New versions start with the `Unknown` classification.

### Current Approach

Reliability classification is currently mocked and assigned manually.

This allows the rollback workflow to be implemented and tested without introducing a monitoring infrastructure prematurely.

### Future Automation

Reliability evaluation may eventually be automated using application execution metrics.

The planned observability flow is:

1. TaskOrchestrator instruments execution metrics using OpenTelemetry.
2. Prometheus collects and stores those metrics.
3. A reliability evaluation component analyzes execution results.
4. The resulting classification is persisted in ConfigVault.

## Rollback Strategy

Rollback is designed around the latest known Stable version of a configuration.

Rather than reactivating or modifying an existing historical version, ConfigVault creates a new version using the content of the latest Stable version.

For example:

| Version | Lifecycle | Reliability |
|---|---|---|
| V1 | Archived | Stable |
| V2 | Active | Unstable |
| V3 | Draft | Unknown |

A rollback based on V1 creates a new revision:

| Version | Lifecycle | Reliability |
|---|---|---|
| V4 | Draft | Unknown |

This approach preserves the complete version history and ensures that every configuration change remains traceable.

The rollback workflow and its activation rules are part of the planned implementation.

## Architecture

The solution follows a layered architecture inspired by Clean Architecture and Domain-Driven Design.

```text
ConfigVault
│
├── ConfigVault.Domain
│   ├── Entities
│   ├── Enums
│   └── Domain Exceptions
│
├── ConfigVault.Application
│   ├── Commands
│   ├── Handlers
│   └── Repository Interfaces
│
├── ConfigVault.Infrastructure
│   ├── Persistence
│   ├── Entity Framework Core
│   └── Repositories
│
└── ConfigVault.Api
    └── Minimal API Endpoints
```

### Domain

Contains business rules, entities, lifecycle transitions, validation, and domain exceptions.

### Application

Coordinates use cases through commands and handlers.

Examples include:

- Create a configuration draft.
- Approve a configuration version.
- Activate a configuration version.
- Reject a pending version.
- Create a new version from an existing configuration.

### Infrastructure

Implements persistence and repository interfaces using Entity Framework Core.

### API

Exposes application use cases through ASP.NET Core Minimal APIs.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Backend platform |
| ASP.NET Core Minimal API | HTTP API |
| Entity Framework Core | ORM and persistence |
| SQLite | Development database |
| xUnit | Automated testing |
| Git | Version control |

PostgreSQL is a potential future persistence target for cloud deployment.

## API Usage

The API exposes configuration management operations.

Illustrative endpoints:

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/config-versions` | Create a new Draft |
| POST | `/config-versions/{id}/approve` | Approve a version |
| POST | `/config-versions/{id}/activate` | Activate a version |
| GET | `/config-versions/{id}` | Retrieve a version |
| GET | `/configurations/{key}/active` | Retrieve the active configuration |

The active configuration endpoint is intended for HTTP Pull integration with consuming applications such as TaskOrchestrator.

## Error Handling

Business rule violations are represented through domain exceptions.

The API translates application errors into appropriate HTTP responses.

- `400 Bad Request`: invalid input or business rule violation.
- `404 Not Found`: requested configuration version does not exist.
- `409 Conflict`: concurrency conflict or conflicting state.

## Testing Strategy

The project uses automated tests at multiple levels.

### Unit Tests

- Domain validation.
- Lifecycle transitions.
- Date invariants.
- Application handler behavior.
- Reliability classification.
- Rollback version creation.

### Integration Tests

- EF Core persistence.
- Database constraints.
- Configuration activation.
- Previous active version archival.
- Concurrent operations.
- Complete configuration lifecycle.

## Future Improvements

- Automated reliability evaluation.
- OpenTelemetry instrumentation for execution metrics.
- Prometheus metrics collection.
- PostgreSQL persistence.
- AWS deployment (ECS Fargate, RDS).
- Infrastructure as Code with Terraform.
- CI/CD automation with GitHub Actions.

## Project Status

**ConfigVault is under active development.**

The current priority is to complete a reliable backend with clear domain invariants, consistent persistence, and a fully tested configuration lifecycle.

Cloud deployment and automated observability are deliberately deferred until the core backend is stable.