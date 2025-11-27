# Research: Deck API

**Phase**: 0 - Outline & Research  
**Date**: 2025-11-27  
**Context**: Technology decisions and patterns for .NET 8 Web API with in-memory deck management

## Research Tasks

### 1. In-Memory Concurrency Patterns for .NET

**Decision**: Use `ConcurrentDictionary<Guid, Deck>` with versioned entities for optimistic locking

**Rationale**:

- `ConcurrentDictionary` provides thread-safe read/write operations for deck storage
- Version property on `Deck` entity enables optimistic concurrency control
- Compare-and-swap pattern via `TryUpdate` prevents lost updates during concurrent draws
- Avoids heavyweight locking mechanisms that would hurt performance

**Implementation Pattern**:

```csharp
public class Deck
{
    public Guid Id { get; init; }
    public List<Card> RemainingCards { get; private set; }
    public int Version { get; private set; }  // Incremented on each modification
    public DateTime LastAccessedAt { get; set; }
}

// Optimistic update pattern
var currentDeck = _decks[deckId];
var updatedDeck = currentDeck with {
    RemainingCards = newCardList,
    Version = currentDeck.Version + 1,
    LastAccessedAt = DateTime.UtcNow
};
if (!_decks.TryUpdate(deckId, updatedDeck, currentDeck))
{
    // Concurrent modification detected - return 409 Conflict
    throw new ConcurrentModificationException();
}
```

**Alternatives Considered**:

- Pessimistic locking with `lock` statements: Rejected due to performance impact and potential deadlocks
- `SemaphoreSlim` per deck: Rejected as overly complex for this use case
- Database with row versioning: Rejected per requirement for in-memory only storage

### 2. Card Shuffling Algorithms

**Decision**: Fisher-Yates shuffle algorithm using `System.Security.Cryptography.RandomNumberGenerator`

**Rationale**:

- Fisher-Yates guarantees uniform distribution of all permutations (unbiased shuffle)
- O(n) time complexity, O(1) space complexity - optimal performance
- `RandomNumberGenerator` provides cryptographically secure randomness (meets SC-008 requirement)
- Standard algorithm, well-understood and easily testable

**Implementation Pattern**:

```csharp
public static void Shuffle<T>(List<T> items)
{
    int n = items.Count;
    while (n > 1)
    {
        n--;
        int k = RandomNumberGenerator.GetInt32(n + 1);
        (items[k], items[n]) = (items[n], items[k]);  // Swap using tuple deconstruction
    }
}
```

**Alternatives Considered**:

- `Random.Shared.Shuffle()`: Available in .NET 8 but uses non-cryptographic random; accepted for simplicity if crypto requirement is relaxed
- Sort by random GUID: Rejected as non-uniform distribution and poor performance
- Third-party libraries: Rejected to minimize dependencies per constitution

### 3. Background Service for Deck Expiration

**Decision**: Implement `IHostedService` with periodic cleanup via `PeriodicTimer`

**Rationale**:

- `IHostedService` is built-in ASP.NET Core mechanism for background tasks
- `PeriodicTimer` (introduced .NET 6) provides modern async-friendly periodic execution
- Runs every 5 minutes to scan for decks inactive >1 hour
- Graceful shutdown support via cancellation token
- No external dependencies required

**Implementation Pattern**:

```csharp
public class DeckExpirationService : BackgroundService
{
    private readonly IDeckService _deckService;
    private readonly PeriodicTimer _timer = new(TimeSpan.FromMinutes(5));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (await _timer.WaitForNextTickAsync(stoppingToken))
        {
            await _deckService.RemoveExpiredDecksAsync(stoppingToken);
        }
    }
}
```

**Alternatives Considered**:

- Hangfire/Quartz.NET: Rejected as over-engineering for simple periodic task
- Timer-based approach: Rejected in favor of modern `PeriodicTimer` pattern
- Lazy expiration on access: Rejected as it doesn't free memory until next access

### 4. ASP.NET Core Controller Best Practices

**Decision**: Controller-based API with standard REST conventions, async actions, proper status codes

**Rationale**:

- Controller-based API (vs minimal APIs) provides better structure for 5 endpoints
- Follows RESTful conventions per constitution principle I
- Standard action filters for validation and error handling
- Built-in model binding and validation with Data Annotations
- OpenAPI/Swagger generation via Swashbuckle (standard tooling)

**Endpoint Design**:

```
POST   /api/decks                 → 201 Created with Location header
GET    /api/decks/{id}            → 200 OK with deck details
POST   /api/decks/{id}/draw       → 200 OK with drawn cards
PUT    /api/decks/{id}/reshuffle  → 200 OK with confirmation
DELETE /api/decks/{id}            → 204 No Content
```

**Status Code Strategy**:

- 200 OK: Successful GET/POST draw/PUT reshuffle
- 201 Created: POST new deck
- 204 No Content: DELETE deck
- 400 Bad Request: Invalid input (draw count negative, draw 0 returns 200 per spec)
- 404 Not Found: Deck ID doesn't exist
- 409 Conflict: Optimistic locking failure, client must retry
- 422 Unprocessable Entity: Insufficient cards for draw request
- 500 Internal Server Error: Unexpected failures

**Alternatives Considered**:

- Minimal APIs: Rejected for this scope; better for very simple APIs or microservices
- GraphQL: Rejected as REST is simpler and meets all requirements
- gRPC: Rejected as spec requires JSON REST endpoints

### 5. DTOs vs Domain Models

**Decision**: Separate DTOs for API contracts, domain models for internal logic

**Rationale**:

- DTOs decouple API contract from internal representation
- Allows evolving domain models without breaking API
- Explicit mapping prevents over-posting vulnerabilities
- Records (`record` keyword) for immutable DTOs
- Classes for domain models that need mutable state

**Pattern**:

```csharp
// Domain model
public class Deck
{
    public Guid Id { get; init; }
    public List<Card> RemainingCards { get; private set; }
    public int Version { get; private set; }
    public DateTime CreatedAt { get; init; }
    public DateTime LastAccessedAt { get; set; }
}

// API DTO
public record DeckResponse(
    Guid Id,
    int RemainingCount,
    IReadOnlyList<CardDto> RemainingCards
);

public record CardDto(string Suit, string Rank);
```

**Alternatives Considered**:

- Single model for domain and API: Rejected as it couples API to implementation
- AutoMapper for mapping: Rejected as manual mapping is simple and explicit for 5 operations

### 6. Validation Strategy

**Decision**: Data Annotations for simple validation, custom validation for business rules

**Rationale**:

- Data Annotations integrated with ASP.NET Core model binding
- Automatic 400 Bad Request responses with validation errors
- Custom validation attributes for domain-specific rules (e.g., `[Range(0, 52)]` for draw count)
- FluentValidation not needed for this simple API (avoiding unnecessary dependency)

**Implementation Pattern**:

```csharp
public record DrawRequest
{
    [Range(0, 52, ErrorMessage = "Count must be between 0 and 52")]
    public int Count { get; init; }
}

// Business rule validation in service layer
public async Task<DrawResult> DrawCardsAsync(Guid deckId, int count)
{
    var deck = await GetDeckAsync(deckId); // Throws if not found

    if (count > deck.RemainingCards.Count)
        throw new InsufficientCardsException(
            $"Cannot draw {count} cards. Only {deck.RemainingCards.Count} remaining.");

    // ... rest of logic
}
```

**Alternatives Considered**:

- FluentValidation: Rejected to minimize dependencies per constitution
- No validation: Rejected as it violates defensive programming and API quality standards

## Summary of Technology Decisions

| Concern         | Decision                                         | Justification                                         |
| --------------- | ------------------------------------------------ | ----------------------------------------------------- |
| **Storage**     | `ConcurrentDictionary<Guid, Deck>`               | Thread-safe, O(1) lookups, built-in                   |
| **Concurrency** | Optimistic locking with version field            | Non-blocking, high performance, detects conflicts     |
| **Shuffling**   | Fisher-Yates + `RandomNumberGenerator`           | Uniform distribution, cryptographically secure        |
| **Expiration**  | `IHostedService` + `PeriodicTimer`               | Modern async pattern, graceful shutdown               |
| **API Style**   | Controller-based REST                            | Structured, follows conventions, good for 5 endpoints |
| **DTOs**        | Separate records for requests/responses          | Decouples API from domain, immutable                  |
| **Validation**  | Data Annotations + service-layer checks          | Simple, integrated, no extra dependencies             |
| **Testing**     | xUnit + FluentAssertions + WebApplicationFactory | Standard .NET testing stack                           |

## Open Questions Resolved

**Q**: Should we use minimal APIs or controllers?  
**A**: Controllers - better structure for 5 endpoints, easier testing, clearer organization

**Q**: How to handle deck expiration cleanup?  
**A**: Background service running every 5 minutes, removing decks inactive >1 hour

**Q**: What happens if two clients draw simultaneously?  
**A**: Optimistic locking with version field; second request gets 409 Conflict and must retry

**Q**: Should we persist anything to disk?  
**A**: No - per spec requirement, in-memory only. Decks lost on restart (documented in assumptions)

**Q**: How to ensure truly random shuffles?  
**A**: Use `RandomNumberGenerator` (cryptographic RNG) with Fisher-Yates algorithm

## Dependencies

**NuGet Packages Required**:

- `Microsoft.AspNetCore.App` (framework, included in .NET 8 SDK)
- `Swashbuckle.AspNetCore` (OpenAPI/Swagger generation)
- `xUnit` (testing framework)
- `xUnit.runner.visualstudio` (test runner)
- `FluentAssertions` (readable test assertions)
- `Microsoft.AspNetCore.Mvc.Testing` (WebApplicationFactory for integration tests)

**No additional third-party dependencies** - adheres to constitution principle of simplicity.

## Performance Considerations

**Expected Performance**:

- Deck creation: ~10ms (generate 52 cards + shuffle)
- Draw operation: ~1ms (remove from list + version update)
- Get deck: ~0.5ms (dictionary lookup + DTO mapping)
- Reshuffle: ~5ms (shuffle existing cards)
- Delete: ~0.5ms (dictionary removal)

**Memory Usage**:

- Per deck: ~2KB (52 cards × 40 bytes/card approx)
- 100 concurrent decks: ~200KB
- Negligible memory footprint for target scale

**Scalability Notes**:

- Single-instance limitation due to in-memory storage (no shared cache)
- For multi-instance deployment, would need Redis or similar (out of scope)
- Current design sufficient for development/demo/low-traffic scenarios
