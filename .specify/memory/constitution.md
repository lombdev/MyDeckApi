<!--
SYNC IMPACT REPORT
==================
Version Change: Initial → 1.0.0
Change Type: MAJOR (Initial constitution establishment)
Modified Principles: N/A (new constitution)
Added Sections:
  - Core Principles (6 principles)
  - API Design Standards
  - Code Quality Standards
  - Development Workflow
  - Governance
Removed Sections: N/A
Templates Status:
  ✅ plan-template.md: Reviewed - Constitution Check section aligns with principles
  ✅ spec-template.md: Reviewed - Requirements and testing approach compatible
  ✅ tasks-template.md: Reviewed - Task structure supports principle-driven development
Follow-up TODOs: None
-->

# MyDeckApi Constitution

## Core Principles

### I. RESTful API Design (NON-NEGOTIABLE)

**All API endpoints MUST follow REST conventions:**

- Use HTTP verbs correctly: GET (read), POST (create), PUT (replace), PATCH (update), DELETE (remove)
- Resource-based URLs (nouns, not verbs): `/api/decks/{id}`, NOT `/api/getDeck`
- Proper HTTP status codes: 200 (OK), 201 (Created), 204 (No Content), 400 (Bad Request), 404 (Not Found), 500 (Server Error)
- Consistent plural resource naming: `/api/cards`, `/api/decks`, `/api/users`
- Use query parameters for filtering, sorting, pagination: `/api/cards?deckId=123&sort=name&page=2`

**Rationale:** RESTful conventions ensure predictable, discoverable APIs that follow web standards. This reduces cognitive load for API consumers and enables tooling compatibility (OpenAPI, Swagger, HTTP clients).

### II. Clean Code & Readability First

**Code MUST prioritize clarity over cleverness:**

- Self-documenting names: classes, methods, variables describe their purpose
- Single Responsibility Principle: each class/method does ONE thing well
- Maximum method length: 30 lines (excluding whitespace/braces)
- Maximum class complexity: avoid classes with >10 public members
- Meaningful names over comments: `CalculateDeckScore()` not `Calculate() // calculates score`
- Use XML documentation comments for all public APIs

**Rationale:** Readable code is maintainable code. Complex solutions breed bugs and slow onboarding. Clear naming eliminates ambiguity and reduces context-switching time during development and code reviews.

### III. .NET Modern Standards (NON-NEGOTIABLE)

**Technology stack requirements:**

- Target .NET 7+ (prefer latest LTS or current)
- Use minimal APIs or controller-based APIs consistently (document choice in project)
- Leverage built-in dependency injection (avoid third-party DI containers without justification)
- Use nullable reference types enabled (`<Nullable>enable</Nullable>`)
- Follow async/await patterns: all I/O operations MUST be async
- Use record types for DTOs and immutable data models
- Apply C# latest language features where they improve clarity (pattern matching, switch expressions, init properties)

**Rationale:** Modern .NET provides performance, safety, and productivity improvements. Async patterns prevent thread blocking. Nullable types catch null reference bugs at compile time. Consistency with platform idioms reduces friction.

### IV. Thorough Automated Testing (NON-NEGOTIABLE)

**Test coverage requirements:**

- Unit tests: all business logic, service classes, utility methods
- Integration tests: API endpoints (HTTP request → response validation)
- Contract tests: validate API request/response schemas match OpenAPI spec
- Test-Driven Development encouraged: write tests first, ensure they fail, then implement
- Minimum 80% code coverage for new features
- All tests MUST pass before merge to main branch

**Testing standards:**

- Use xUnit as testing framework (or NUnit with documented justification)
- Use Fluent Assertions for readable test assertions
- Use WebApplicationFactory for integration testing
- Mock external dependencies (databases, APIs) in unit tests
- Use in-memory or test databases for integration tests

**Rationale:** Automated tests are executable documentation and safety nets. Integration tests catch real-world failures. High coverage prevents regressions. TDD ensures code is testable by design.

### V. Simplicity & No Over-Engineering (NON-NEGOTIABLE)

**Start simple, add complexity only when needed:**

- YAGNI (You Aren't Gonna Need It): implement current requirements, not anticipated future ones
- Avoid premature abstraction: copy-paste twice is acceptable, third time refactor
- No design patterns without clear justification documented in code/PR
- No layers/projects unless crossing bounded contexts or supporting multiple deployment targets
- Repository pattern NOT required unless multiple data sources or testability demands it
- Direct EF Core usage acceptable for simple CRUD operations

**Complexity justification:**
When violating simplicity (adding abstraction/pattern/layer), document:

- What problem this solves NOW (not hypothetically)
- Why simpler approaches fail
- What the complexity costs (maintenance, cognitive load)

**Rationale:** Over-engineering wastes time and creates maintenance burden. Simple solutions are faster to build, easier to understand, and cheaper to change. Premature abstractions lock in wrong assumptions.

### VI. Consistent Naming & Structure

**Naming conventions (follow Microsoft C# guidelines):**

- PascalCase: classes, methods, properties, public fields, namespaces
- camelCase: private fields, local variables, parameters
- Prefix interfaces with `I`: `ICardService`, `IDeckRepository`
- Suffix async methods with `Async`: `GetDeckAsync`, `SaveCardAsync`
- Controller suffix for controllers: `DecksController`, `CardsController`
- Service suffix for service classes: `DeckService`, `CardValidationService`
- Exception suffix for exceptions: `DeckNotFoundException`, `InvalidCardException`

**Project structure:**

- Controllers in `Controllers/` folder
- Business logic in `Services/` folder
- Data models in `Models/` folder
- DTOs in `Models/Dtos/` folder
- Data access in `Data/` or `Repositories/` folder
- Middleware in `Middleware/` folder
- Validation in `Validators/` folder (if using FluentValidation)

**Rationale:** Consistent naming eliminates guesswork. Following .NET conventions makes code familiar to any .NET developer. Predictable structure speeds up navigation and onboarding.

## API Design Standards

### Versioning Strategy

- API versioning via URL path: `/api/v1/decks`, `/api/v2/decks`
- Version only when introducing breaking changes
- Support previous version for minimum 6 months after new version release
- Document breaking changes and migration path in release notes

### Response Formats

- All responses return JSON (application/json)
- Use consistent response envelope for errors:
  ```json
  {
    "error": {
      "code": "DECK_NOT_FOUND",
      "message": "Deck with ID 123 was not found",
      "details": {}
    }
  }
  ```
- Success responses return resource directly (no envelope for 200/201)
- Pagination response includes metadata:
  ```json
  {
    "data": [...],
    "page": 1,
    "pageSize": 20,
    "totalCount": 150,
    "totalPages": 8
  }
  ```

### Validation

- Model validation using Data Annotations or FluentValidation
- Return 400 Bad Request with validation errors in consistent format
- Validate all inputs: route parameters, query strings, request bodies

## Code Quality Standards

### Static Analysis

- Enable all .NET code analyzers (StyleCop, Roslyn analyzers)
- Treat warnings as errors in CI/CD pipeline
- Use `.editorconfig` for consistent formatting
- Run code analysis on every build

### Logging & Observability

- Use built-in `ILogger<T>` for all logging
- Log levels: Trace (detailed debug), Debug (diagnostics), Information (flow), Warning (unexpected), Error (failures), Critical (crashes)
- Log structured data: `logger.LogInformation("Deck {DeckId} loaded by user {UserId}", deckId, userId)`
- Never log sensitive data (passwords, tokens, PII without sanitization)
- Include correlation IDs for request tracing

### Performance Considerations

- Use pagination for collection endpoints (default page size: 20, max: 100)
- Apply database query optimization: use `.AsNoTracking()` for read-only queries
- Implement caching for frequently accessed, rarely changed data (document TTL)
- Use async streams (`IAsyncEnumerable<T>`) for large result sets

## Development Workflow

### Branch Strategy

- Main branch: `main` (protected, requires PR approval)
- Feature branches: `###-feature-name` (numbered per spec)
- Hotfix branches: `hotfix-description`
- All commits to `main` via Pull Request only

### Pull Request Requirements

- PR title follows pattern: `feat: add deck filtering` or `fix: deck deletion bug`
- All CI checks pass (build, tests, code analysis)
- Code review approval from at least one team member
- Constitution compliance verified (checklist in PR template)
- No merge conflicts

### Definition of Done

A feature is complete when:

1. Code implemented and follows all principles
2. Unit tests written and passing (>80% coverage for new code)
3. Integration tests written and passing
4. API documented in OpenAPI/Swagger
5. Code reviewed and approved
6. Merged to main branch
7. Deployed to staging environment

## Governance

### Constitution Authority

This constitution supersedes all other coding practices, style guides, and conventions unless explicitly documented as exceptions. When conflicts arise between this constitution and external standards, this constitution takes precedence.

### Amendment Process

**Constitution changes require:**

1. Proposal document explaining change rationale and impact
2. Review by all active project maintainers
3. Update to affected templates, documentation, and code
4. Migration plan for existing code if necessary
5. Version bump following semantic versioning (see below)

**Version Bumping Rules:**

- **MAJOR** (X.0.0): Remove or fundamentally redefine principles; introduce backward-incompatible governance changes
- **MINOR** (x.Y.0): Add new principles, sections, or materially expand existing guidance
- **PATCH** (x.y.Z): Clarifications, wording improvements, typo fixes, non-semantic refinements

### Compliance & Enforcement

- All Pull Requests MUST pass Constitution Check (defined in plan-template.md)
- Code reviews MUST verify principle adherence
- Complexity violations MUST be justified in Complexity Tracking section of plan
- Constitution violations block merge unless exception granted by project lead with documented rationale

### Continuous Improvement

- Constitution reviewed quarterly for relevance and effectiveness
- Feedback from team retrospectives incorporated into amendments
- Metrics tracked: test coverage, code complexity, API consistency scores

**Version**: 1.0.0 | **Ratified**: 2025-11-27 | **Last Amended**: 2025-11-27
