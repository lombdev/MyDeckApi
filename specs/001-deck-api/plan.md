# Implementation Plan: Deck API

**Branch**: `001-deck-api` | **Date**: 2025-11-27 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-deck-api/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

Build a RESTful Web API that provides access to a standard 52-card deck with operations to create shuffled decks, draw cards, query remaining cards, reshuffle, and discard. The API will use .NET 8 with ASP.NET Core, store deck state in-memory with optimistic locking for concurrency control, and provide JSON REST endpoints. All decks expire after 1 hour of inactivity. Testing will use xUnit with integration tests via WebApplicationFactory.

## Technical Context

**Language/Version**: C# / .NET 8  
**Primary Dependencies**: ASP.NET Core 8.0 (minimal dependencies, standard framework only)  
**Storage**: In-memory concurrent dictionary with optimistic locking (version-based concurrency control)  
**Testing**: xUnit + FluentAssertions + WebApplicationFactory for integration tests  
**Target Platform**: Cross-platform (Windows/Linux/macOS), containerizable  
**Project Type**: Single Web API project (minimal structure)  
**Performance Goals**: <500ms deck creation, <300ms draw operations, support 100+ concurrent decks  
**Constraints**: In-memory only (no persistence), 1-hour deck expiration, optimistic locking for concurrency  
**Scale/Scope**: 5 endpoints (POST deck, GET deck, POST draw, PUT reshuffle, DELETE deck), stateful in-memory service

## Constitution Check

_GATE: Must pass before Phase 0 research. Re-check after Phase 1 design._

Verify compliance with MyDeckApi Constitution principles:

- [x] **RESTful API Design**: All endpoints use HTTP verbs correctly (POST /decks, GET /decks/{id}, POST /decks/{id}/draw, PUT /decks/{id}/reshuffle, DELETE /decks/{id}), resource-based URLs, proper status codes (200/201/204/400/404/409/500)
- [x] **Clean Code & Readability**: Will use self-documenting names, SRP for services, methods <30 lines, XML docs for public APIs
- [x] **`.NET` Modern Standards**: .NET 8, async/await for all operations, nullable reference types enabled, modern C# features (records for DTOs, pattern matching)
- [x] **Thorough Automated Testing**: Unit tests for DeckService and card logic, integration tests for all 5 endpoints using WebApplicationFactory, target >80% coverage
- [x] **Simplicity & No Over-Engineering**: Single project structure, no repository pattern (direct in-memory service), no unnecessary layers, YAGNI applied
- [x] **Consistent Naming & Structure**: PascalCase/camelCase conventions, standard Controllers/Models/Services folders, async suffix, controller/service naming

_No violations. All principles align with feature requirements. No complexity justification needed._

## Project Structure

### Documentation (this feature)

```text
specs/001-deck-api/
├── spec.md              # Feature specification with clarifications
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output - technology decisions and patterns
├── data-model.md        # Phase 1 output - entity definitions
├── quickstart.md        # Phase 1 output - setup and testing guide
├── contracts/           # Phase 1 output - OpenAPI schemas
│   ├── create-deck.yaml
│   ├── get-deck.yaml
│   ├── draw-cards.yaml
│   ├── reshuffle-deck.yaml
│   └── delete-deck.yaml
├── checklists/          # Quality validation
│   └── requirements.md
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)

```text
MyDeckApi/
├── MyDeckApi.csproj              # Single .NET 8 Web API project
├── Program.cs                    # Application entry point, DI configuration
├── appsettings.json              # Configuration
├── appsettings.Development.json  # Dev-specific config
│
├── Controllers/
│   └── DecksController.cs        # All 5 REST endpoints
│
├── Models/
│   ├── Deck.cs                   # Domain entity with version for optimistic locking
│   ├── Card.cs                   # Card entity (suit, rank)
│   ├── DeckResponse.cs           # DTO for API responses
│   ├── DrawRequest.cs            # DTO for draw operation
│   └── ErrorResponse.cs          # Standard error format
│
├── Services/
│   ├── IDeckService.cs           # Service interface
│   ├── DeckService.cs            # Business logic, in-memory storage, concurrency
│   └── DeckExpirationService.cs  # Background service for 1-hour expiration
│
└── Validators/                   # Optional - if using FluentValidation
    └── DrawRequestValidator.cs

tests/
├── MyDeckApi.Tests.csproj
│
├── Unit/
│   ├── DeckServiceTests.cs       # Unit tests for deck operations
│   ├── CardTests.cs              # Unit tests for card logic
│   └── DeckExpirationTests.cs    # Unit tests for expiration logic
│
├── Integration/
│   ├── DecksApiTests.cs          # Integration tests using WebApplicationFactory
│   ├── ConcurrencyTests.cs       # Tests for optimistic locking behavior
│   └── ExpirationTests.cs        # Tests for 1-hour expiration
│
└── Helpers/
    └── TestWebApplicationFactory.cs  # Custom factory for testing
```

**Structure Decision**: Single .NET Web API project structure selected (Option 1 from template). This is the default and appropriate choice because:

- Single bounded context (deck management only)
- No external data sources requiring abstraction
- In-memory storage doesn't justify repository pattern
- Simple business logic doesn't require separate application layer
- Follows constitution principle V (Simplicity & No Over-Engineering)

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
| --------- | ---------- | ------------------------------------ |
| _None_    | N/A        | N/A                                  |

**No complexity violations** - This implementation adheres to all constitution principles without exceptions.

---

## Phase Outputs Summary

### Phase 0: Outline & Research ✅

**Output**: [research.md](./research.md)

**Key Decisions**:

- In-memory storage with `ConcurrentDictionary<Guid, Deck>`
- Optimistic locking using version field with compare-and-swap
- Fisher-Yates shuffle with `RandomNumberGenerator` for cryptographic randomness
- `IHostedService` + `PeriodicTimer` for background expiration cleanup
- Controller-based REST API (not minimal APIs)
- Separate DTOs (records) from domain models (classes)
- Data Annotations for validation (no FluentValidation dependency)

### Phase 1: Design & Contracts ✅

**Outputs**:

- [data-model.md](./data-model.md) - Entity definitions with relationships and validation
- [contracts/](./contracts/) - OpenAPI 3.0 schemas for all 5 endpoints
- [quickstart.md](./quickstart.md) - Developer setup and testing guide
- `.github/agents/copilot-instructions.md` - Updated agent context

**Key Artifacts**:

- 3 domain entities: `Deck`, `Card`, `DrawOperation`
- 6 DTOs: `CreateDeckResponse`, `DeckResponse`, `DrawRequest`, `DrawResponse`, `CardDto`, `ErrorResponse`
- 5 OpenAPI contracts with request/response schemas and status codes
- Comprehensive quickstart with setup, testing, and troubleshooting

### Phase 2: Implementation Tasks ⏭️

**Next Step**: Run `/speckit.tasks` to generate step-by-step implementation tasks

This will create `tasks.md` with:

- File-by-file creation order
- Code snippets and implementation guidance
- Test-driven development workflow
- Definition of done for each task

---

## Post-Design Constitution Re-Check ✅

**Status**: All principles remain satisfied after design phase completion.

- ✅ **RESTful API Design**: All 5 endpoints follow REST conventions per OpenAPI contracts
- ✅ **Clean Code & Readability**: Design promotes SRP with clear separation (Controller → Service → Models)
- ✅ **`.NET` Modern Standards**: .NET 8, records for DTOs, async throughout, nullable enabled
- ✅ **Thorough Automated Testing**: Test structure defined (Unit/Integration split), WebApplicationFactory pattern
- ✅ **Simplicity & No Over-Engineering**: Single project, no unnecessary abstractions, direct in-memory storage
- ✅ **Consistent Naming & Structure**: Standard folder layout, PascalCase/camelCase, async suffix conventions

**No new violations introduced during design.**

---

## Implementation Readiness Checklist

- [x] Technical context fully defined (language, frameworks, storage)
- [x] Constitution check passed (no violations)
- [x] Research completed with technology decisions documented
- [x] Data model defined with entities, relationships, and validation rules
- [x] API contracts created (OpenAPI schemas for all endpoints)
- [x] Project structure defined (single .NET Web API project)
- [x] Developer quickstart guide created
- [x] Agent context updated with tech stack

**Status**: ✅ **READY FOR IMPLEMENTATION**

Proceed to `/speckit.tasks` to generate implementation tasks.

---

## Quick Reference

**Branch**: `001-deck-api`  
**Feature**: Deck API  
**Tech Stack**: .NET 8 Web API, in-memory storage, xUnit  
**Endpoints**: 5 REST endpoints (create, get, draw, reshuffle, delete)  
**Key Pattern**: Optimistic locking with version-based concurrency control  
**Performance**: <500ms create, <300ms draw, 100+ concurrent decks  
**Expiration**: 1 hour inactivity, 5-minute cleanup cycle

**Documentation**:

- [spec.md](./spec.md) - Feature specification with clarifications
- [research.md](./research.md) - Technology decisions and patterns
- [data-model.md](./data-model.md) - Entity definitions
- [contracts/](./contracts/) - OpenAPI schemas
- [quickstart.md](./quickstart.md) - Setup and testing guide
