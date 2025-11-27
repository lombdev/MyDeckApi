# Tasks: Deck API

**Branch**: `001-deck-api` | **Feature**: [spec.md](./spec.md) | **Plan**: [plan.md](./plan.md)  
**Input**: Design documents from `/specs/001-deck-api/`  
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Per MyDeckApi Constitution Principle IV, thorough automated testing is NON-NEGOTIABLE. All features MUST include unit tests, integration tests, and >80% code coverage.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `- [ ] [ID] [P?] [Story?] Description with file path`

- **Checkbox**: `- [ ]` for incomplete, `- [x]` for complete
- **[ID]**: Sequential task number (T001, T002, T003...)
- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1, US2, US3, US4, US5)
- Include exact file paths in descriptions

## Path Conventions

Single .NET Web API project structure (as per plan.md):

- Main project: `MyDeckApi/` at repository root
- Tests: `tests/` at repository root
- Follow .NET PascalCase conventions

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [x] T001 Create .NET 8 Web API project: `dotnet new webapi -n MyDeckApi -f net8.0` with nullable reference types enabled
- [x] T002 [P] Create test project: `dotnet new xunit -n MyDeckApi.Tests -f net8.0` in tests/ directory
- [x] T003 [P] Add NuGet packages: Swashbuckle.AspNetCore, FluentAssertions, Microsoft.AspNetCore.Mvc.Testing to appropriate projects
- [x] T004 [P] Configure .editorconfig for C# 12, enable nullable reference types in MyDeckApi.csproj (`<Nullable>enable</Nullable>`)
- [x] T005 [P] Create folder structure: MyDeckApi/Controllers/, MyDeckApi/Models/, MyDeckApi/Services/, tests/Unit/, tests/Integration/
- [x] T006 Configure appsettings.json with DeckSettings (ExpirationMinutes: 60, CleanupIntervalMinutes: 5)
- [x] T007 [P] Setup Swagger/OpenAPI in Program.cs with XML documentation enabled
- [x] T008 [P] Create .gitignore for .NET projects (bin/, obj/, .vs/, etc.)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [x] T009 Create Card record in MyDeckApi/Models/Card.cs with Suit and Rank properties, validation constants, GenerateStandardDeck() factory method
- [x] T010 Create Deck class in MyDeckApi/Models/Deck.cs with Id, RemainingCards, Version, CreatedAt, LastAccessedAt, CreateNew() factory, DrawCards(), Reshuffle() methods
- [x] T011 [P] Create DTOs in MyDeckApi/Models/: CardDto.cs, CreateDeckResponse.cs, DeckResponse.cs, DrawRequest.cs, DrawResponse.cs, ErrorResponse.cs
- [x] T012 Create IDeckService interface in MyDeckApi/Services/IDeckService.cs with all 5 operation signatures (CreateDeckAsync, GetDeckAsync, DrawCardsAsync, ReshuffleDeckAsync, DeleteDeckAsync)
- [x] T013 Implement DeckService in MyDeckApi/Services/DeckService.cs with ConcurrentDictionary storage and optimistic locking via TryUpdate
- [x] T014 Implement DeckExpirationService (IHostedService) in MyDeckApi/Services/DeckExpirationService.cs with PeriodicTimer (5 min interval)
- [x] T015 Register services in Program.cs: AddSingleton<IDeckService, DeckService>, AddHostedService<DeckExpirationService>
- [x] T016 [P] Configure global exception handling middleware in Program.cs returning ErrorResponse for unhandled exceptions
- [x] T017 [P] Configure CORS policy in Program.cs for development (if needed)

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - Create New Shuffled Deck (Priority: P1) 🎯 MVP

**Goal**: Allow clients to request a new shuffled 52-card deck and receive a unique deck identifier

**Independent Test**: Create deck via POST /api/decks, verify 201 Created, unique Guid returned, 52 cards exist

### Tests for User Story 1 (REQUIRED) ⚠️

- [x] T018 [P] [US1] Unit test for Card.GenerateStandardDeck() in tests/Unit/CardTests.cs - verify 52 cards, all suits/ranks present
- [x] T019 [P] [US1] Unit test for Deck.CreateNew() in tests/Unit/DeckTests.cs - verify shuffled, unique ID, version=1, timestamps set
- [x] T020 [P] [US1] Unit test for DeckService.CreateDeckAsync() in tests/Unit/DeckServiceTests.cs - verify deck added to storage, returns correct response
- [x] T021 [US1] Integration test for POST /api/decks in tests/Integration/CreateDeckTests.cs using WebApplicationFactory - verify 201 status, Location header, response structure

### Implementation for User Story 1

- [x] T022 [US1] Implement POST endpoint in MyDeckApi/Controllers/DecksController.cs: CreateDeck() action calling IDeckService.CreateDeckAsync()
- [x] T023 [US1] Add XML documentation comments to CreateDeck endpoint describing operation, response codes (201, 500)
- [x] T024 [US1] Verify endpoint returns 201 Created with Location header: `/api/decks/{deckId}` and CreateDeckResponse body

**Checkpoint**: User Story 1 complete - clients can create decks and receive unique identifiers

---

## Phase 4: User Story 2 - Draw Cards from Deck (Priority: P1) 🎯 MVP

**Goal**: Allow clients to draw one or more cards from their deck, maintaining state and handling edge cases

**Independent Test**: Create deck, draw N cards, verify correct cards returned, remaining count decreases, cards not duplicated

### Tests for User Story 2 (REQUIRED) ⚠️

- [x] T025 [P] [US2] Unit test for Deck.DrawCards() in tests/Unit/DeckTests.cs - verify cards removed, version incremented, LastAccessedAt updated
- [x] T026 [P] [US2] Unit test for Deck.DrawCards() edge cases in tests/Unit/DeckTests.cs - draw 0 (success), draw > remaining (exception), draw from empty (exception)
- [x] T027 [P] [US2] Unit test for DeckService.DrawCardsAsync() in tests/Unit/DeckServiceTests.cs - verify deck not found, insufficient cards, concurrency conflict scenarios
- [x] T028 [US2] Integration test for POST /api/decks/{id}/draw in tests/Integration/DrawCardsTests.cs - verify 200 OK, drawn cards returned, remaining count correct
- [x] T029 [US2] Integration test for draw edge cases in tests/Integration/DrawCardsTests.cs - draw 0 (200), draw too many (422), deck not found (404), concurrent draws (409)

### Implementation for User Story 2

- [x] T030 [US2] Implement DrawCardsAsync in DeckService with optimistic locking: get deck, validate count, update via TryUpdate, return 409 on conflict
- [x] T031 [US2] Add custom exceptions in MyDeckApi/Models/: DeckNotFoundException.cs, InsufficientCardsException.cs, ConcurrentModificationException.cs
- [x] T032 [US2] Implement POST /api/decks/{id}/draw endpoint in DecksController.cs with [Range(0, 52)] validation on DrawRequest.Count
- [x] T033 [US2] Add exception handling in controller: 404 for DeckNotFound, 422 for InsufficientCards, 409 for ConcurrentModification, 400 for validation errors
- [x] T034 [US2] Add XML documentation to DrawCards endpoint describing parameters, response codes (200, 400, 404, 409, 422, 500)

**Checkpoint**: User Story 2 complete - clients can draw cards with proper validation and concurrency handling

---

## Phase 5: User Story 3 - Check Remaining Cards (Priority: P2)

**Goal**: Allow clients to query deck state without modifying it, returning count and full list of remaining cards

**Independent Test**: Create deck, draw some cards, GET deck details, verify count and list match expected state

### Tests for User Story 3 (REQUIRED) ⚠️

- [x] T035 [P] [US3] Unit test for DeckService.GetDeckAsync() in tests/Unit/DeckServiceTests.cs - verify deck found, not found throws exception, LastAccessedAt updated
- [x] T036 [US3] Integration test for GET /api/decks/{id} in tests/Integration/GetDeckTests.cs - verify 200 OK, response includes count and full card list
- [x] T037 [US3] Integration test for GET deck edge cases in tests/Integration/GetDeckTests.cs - deck not found (404), expired deck (404)

### Implementation for User Story 3

- [x] T038 [US3] Implement GetDeckAsync in DeckService: retrieve deck from storage, update LastAccessedAt, return DeckResponse DTO
- [x] T039 [US3] Implement GET /api/decks/{id} endpoint in DecksController.cs calling IDeckService.GetDeckAsync()
- [x] T040 [US3] Add exception handling for DeckNotFoundException returning 404 with ErrorResponse
- [x] T041 [US3] Add XML documentation to GetDeck endpoint describing response structure and status codes (200, 404, 500)

**Checkpoint**: User Story 3 complete - clients can query deck state for game logic decisions

---

## Phase 6: User Story 4 - Reshuffle Existing Deck (Priority: P3)

**Goal**: Allow clients to reshuffle remaining cards without creating a new deck or restoring drawn cards

**Independent Test**: Create deck, draw some cards, reshuffle, verify remaining cards randomized, drawn cards not restored, version incremented

### Tests for User Story 4 (REQUIRED) ⚠️

- [x] T042 [P] [US4] Unit test for Deck.Reshuffle() in tests/Unit/DeckTests.cs - verify cards shuffled, version incremented, LastAccessedAt updated, count unchanged
- [x] T043 [P] [US4] Unit test for DeckService.ReshuffleDeckAsync() in tests/Unit/DeckServiceTests.cs - verify deck not found throws exception, empty deck handled
- [x] T044 [US4] Integration test for PUT /api/decks/{id}/reshuffle in tests/Integration/ReshuffleDeckTests.cs - verify 200 OK, confirmation message, remaining count
- [x] T045 [US4] Integration test for reshuffle edge cases in tests/Integration/ReshuffleDeckTests.cs - deck not found (404), empty deck (422)

### Implementation for User Story 4

- [x] T046 [US4] Implement ReshuffleDeckAsync in DeckService: get deck, check if empty, call Reshuffle(), return confirmation with remaining count
- [x] T047 [US4] Implement PUT /api/decks/{id}/reshuffle endpoint in DecksController.cs calling IDeckService.ReshuffleDeckAsync()
- [x] T048 [US4] Add validation for empty deck reshuffle (return 422 Unprocessable Entity)
- [x] T049 [US4] Add XML documentation to ReshuffleDeck endpoint describing operation and status codes (200, 404, 422, 500)

**Checkpoint**: User Story 4 complete - clients can reshuffle decks mid-game

---

## Phase 7: User Story 5 - Discard Deck (Priority: P3)

**Goal**: Allow clients to explicitly delete decks to free resources immediately

**Independent Test**: Create deck, delete deck via DELETE /api/decks/{id}, verify 204 No Content, subsequent operations return 404

### Tests for User Story 5 (REQUIRED) ⚠️

- [x] T050 [P] [US5] Unit test for DeckService.DeleteDeckAsync() in tests/Unit/DeckServiceTests.cs - verify deck removed from storage, idempotent delete (no error on re-delete)
- [x] T051 [US5] Integration test for DELETE /api/decks/{id} in tests/Integration/DeleteDeckTests.cs - verify 204 No Content, deck inaccessible after deletion
- [x] T052 [US5] Integration test for delete edge cases in tests/Integration/DeleteDeckTests.cs - deck not found (404), double delete (404)

### Implementation for User Story 5

- [x] T053 [US5] Implement DeleteDeckAsync in DeckService: remove deck from ConcurrentDictionary, return success
- [x] T054 [US5] Implement DELETE /api/decks/{id} endpoint in DecksController.cs calling IDeckService.DeleteDeckAsync()
- [x] T055 [US5] Handle DeckNotFoundException returning 404 for already-deleted or non-existent decks
- [x] T056 [US5] Add XML documentation to DeleteDeck endpoint describing operation and status codes (204, 404, 500)

**Checkpoint**: User Story 5 complete - clients can explicitly clean up decks

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories and final quality assurance

- [x] T057 [P] Add comprehensive unit tests for DeckExpirationService in tests/Unit/DeckExpirationServiceTests.cs - verify 1-hour expiration logic, cleanup intervals
- [x] T058 [P] Add integration test for concurrent access in tests/Integration/ConcurrencyTests.cs - multiple clients creating/drawing from decks simultaneously
- [x] T059 [P] Add integration test for deck expiration in tests/Integration/ExpirationTests.cs - verify decks expire after 1 hour, cleanup runs correctly
- [x] T060 [P] Add performance tests verifying SC-001 (<500ms deck creation) and SC-002 (<300ms draw) in tests/Integration/PerformanceTests.cs
- [x] T061 [P] Verify randomness test for SC-008 in tests/Unit/CardTests.cs - create 100 decks, verify no two have identical order
- [x] T062 Code review: Verify all methods <30 lines per constitution principle II
- [x] T063 Code review: Verify all public APIs have XML documentation comments per constitution principle II
- [x] T064 Code review: Verify async suffix on all async methods per constitution principle VI
- [x] T065 Run `dotnet build /p:TreatWarningsAsErrors=true` - fix any analyzer warnings
- [x] T066 Run `dotnet test` - verify all tests pass with >80% code coverage
- [x] T067 Run `dotnet format --verify-no-changes` - verify code formatting consistency
- [x] T068 [P] Update README.md with quickstart instructions, link to specs/001-deck-api/quickstart.md
- [x] T069 [P] Add health check endpoint GET /health returning 200 OK for monitoring
- [x] T070 Validate against quickstart.md: follow all setup steps, verify all cURL examples work
- [x] T071 Final constitution compliance check: verify all 6 principles met (RESTful, Clean Code, .NET Modern, Testing, Simplicity, Naming)

---

## Dependencies & Execution Order

### Phase Dependencies

```
Phase 1 (Setup)
    ↓
Phase 2 (Foundational) ← BLOCKS all user stories
    ↓
    ├── Phase 3 (US1 - P1) 🎯 MVP ←┐
    ├── Phase 4 (US2 - P1) 🎯 MVP  ├─ Can run in parallel after Phase 2
    ├── Phase 5 (US3 - P2)         │
    ├── Phase 6 (US4 - P3)         │
    └── Phase 7 (US5 - P3) ────────┘
    ↓
Phase 8 (Polish)
```

### User Story Completion Order

**Recommended Sequential**:

1. US1 (Create Deck) - Foundation for all operations
2. US2 (Draw Cards) - Core interaction, completes MVP with US1
3. US3 (Get Deck) - Visibility enhancement
4. US4 (Reshuffle) - Convenience feature
5. US5 (Delete Deck) - Cleanup operation

**Parallel Opportunities** (if team capacity allows):

- After Phase 2: US1, US2, US3, US4, US5 can all start simultaneously
- Within each phase: Tasks marked [P] can run in parallel
- Testing and implementation within a story can be parallel (TDD: write test, implement)

### MVP Definition

**Minimum Viable Product = US1 + US2**:

- US1: Create shuffled decks with unique IDs
- US2: Draw cards with validation and concurrency control

This provides complete basic deck functionality. US3-US5 are enhancements.

---

## Implementation Strategy

### Test-Driven Development (Recommended)

For each user story phase:

1. Write all tests FIRST (T0XX tests)
2. Verify tests FAIL (red)
3. Implement functionality (T0XX implementation tasks)
4. Verify tests PASS (green)
5. Refactor if needed
6. Move to next story

### Task Tracking

- Update checkboxes in this file as tasks complete: `- [ ]` → `- [x]`
- Commit after each completed phase
- Use git branch `001-deck-api` for all work
- PR to main when all phases complete and tests pass

### Definition of Done (per story)

- [ ] All tests written and passing
- [ ] Code follows constitution principles
- [ ] XML documentation on public APIs
- [ ] Integration test verifies end-to-end flow
- [ ] No compiler warnings
- [ ] Code coverage >80% for new code
- [ ] Independent test criteria from spec.md validated

---

## Summary

- **Total Tasks**: 71
- **Parallel Opportunities**: 25 tasks marked [P]
- **User Stories**: 5 (US1-P1, US2-P1, US3-P2, US4-P3, US5-P3)
- **MVP Tasks**: T001-T034 (Setup + Foundational + US1 + US2 = 34 tasks)
- **Estimated MVP Effort**: 2-3 days for experienced .NET developer
- **Full Feature Effort**: 4-5 days including all stories and polish

**Next Step**: Begin with Phase 1 (Setup), task T001
