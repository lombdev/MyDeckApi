# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]
**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: [e.g., C# / .NET 8, Python 3.11, TypeScript 5.x or NEEDS CLARIFICATION]  
**Primary Dependencies**: [e.g., ASP.NET Core, Entity Framework Core, FastAPI, React or NEEDS CLARIFICATION]  
**Storage**: [if applicable, e.g., SQL Server, PostgreSQL, CosmosDB, files or N/A]  
**Testing**: [e.g., xUnit + FluentAssertions, pytest, Jest or NEEDS CLARIFICATION]  
**Target Platform**: [e.g., Windows/Linux server, Azure App Service, Docker, iOS 15+ or NEEDS CLARIFICATION]
**Project Type**: [single/web/mobile - determines source structure]  
**Performance Goals**: [domain-specific, e.g., 1000 req/s, <200ms p95 response, 10k lines/sec, 60 fps or NEEDS CLARIFICATION]  
**Constraints**: [domain-specific, e.g., <200ms p95, <100MB memory, offline-capable, HTTPS only or NEEDS CLARIFICATION]  
**Scale/Scope**: [domain-specific, e.g., 10k users, 1M records, 50 endpoints or NEEDS CLARIFICATION]

## Constitution Check

_GATE: Must pass before Phase 0 research. Re-check after Phase 1 design._

Verify compliance with MyDeckApi Constitution principles:

- [ ] **RESTful API Design**: All endpoints use HTTP verbs correctly, resource-based URLs, proper status codes, consistent naming
- [ ] **Clean Code & Readability**: Self-documenting names, SRP, methods <30 lines, XML docs for public APIs
- [ ] **.NET Modern Standards**: .NET 7+, async/await patterns, nullable reference types enabled, modern C# features
- [ ] **Thorough Automated Testing**: Unit tests for business logic, integration tests for endpoints, contract tests for API schemas, >80% coverage
- [ ] **Simplicity & No Over-Engineering**: YAGNI applied, no premature abstraction, complexity justified if added
- [ ] **Consistent Naming & Structure**: PascalCase/camelCase conventions, standard folder structure, Microsoft C# guidelines

_If any violations exist, document in Complexity Tracking section with justification._

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)

<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., MyDeckApi.Core, MyDeckApi.Tests). The delivered plan must
  not include Option labels.
-->

```text
# [REMOVE IF UNUSED] Option 1: Single .NET Web API project (DEFAULT for MyDeckApi)
src/
├── Controllers/    # API endpoints
├── Models/         # Domain entities and DTOs
├── Services/       # Business logic
├── Data/           # DbContext, repositories (if needed)
├── Middleware/     # Custom middleware
├── Validators/     # FluentValidation validators (if used)
└── Program.cs      # Application entry point

tests/
├── Contract/       # API contract tests
├── Integration/    # Integration tests (WebApplicationFactory)
└── Unit/           # Unit tests for services/logic

# [REMOVE IF UNUSED] Option 2: Multi-project .NET solution (when "multiple bounded contexts" detected)
src/
├── MyDeckApi.Core/        # Domain models, interfaces
├── MyDeckApi.Application/ # Business logic, services
├── MyDeckApi.Infrastructure/ # Data access, external services
└── MyDeckApi.Api/         # Controllers, Program.cs

tests/
├── MyDeckApi.Tests.Unit/
├── MyDeckApi.Tests.Integration/
└── MyDeckApi.Tests.Contract/

# [REMOVE IF UNUSED] Option 3: Web application with separate frontend (when "React/Angular/Vue" detected)
backend/
├── src/
│   ├── Controllers/
│   ├── Models/
│   └── Services/
└── tests/

frontend/
├── src/
│   ├── components/
│   ├── pages/
│   └── services/
└── tests/

# [REMOVE IF UNUSED] Option 3: Mobile + API (when "iOS/Android" detected)
api/
└── [same as backend above]

ios/ or android/
└── [platform-specific structure: feature modules, UI flows, platform tests]
```

**Structure Decision**: [Document the selected structure and reference the real
directories captured above]

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation                  | Why Needed         | Simpler Alternative Rejected Because |
| -------------------------- | ------------------ | ------------------------------------ |
| [e.g., 4th project]        | [current need]     | [why 3 projects insufficient]        |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient]  |
