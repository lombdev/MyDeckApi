# Data Model: Deck API

**Phase**: 1 - Design & Contracts  
**Date**: 2025-11-27  
**Context**: Entity definitions, relationships, and validation rules

## Domain Entities

### Card

Represents a single playing card with suit and rank.

**Properties**:

- `Suit` (string, required): One of "Hearts", "Diamonds", "Clubs", "Spades"
- `Rank` (string, required): One of "Ace", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King"

**Validation Rules**:

- Suit must be exactly one of the four standard suits (case-sensitive)
- Rank must be exactly one of the thirteen standard ranks (case-sensitive)
- Cards are immutable once created

**Relationships**:

- Belongs to one Deck (composition relationship)

**Implementation Notes**:

```csharp
public record Card(string Suit, string Rank)
{
    public static readonly string[] ValidSuits = { "Hearts", "Diamonds", "Clubs", "Spades" };
    public static readonly string[] ValidRanks = { "Ace", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King" };

    // Factory method to generate standard 52-card deck
    public static List<Card> GenerateStandardDeck()
    {
        return ValidSuits
            .SelectMany(suit => ValidRanks.Select(rank => new Card(suit, rank)))
            .ToList();
    }
}
```

---

### Deck

Represents a deck instance with state management and concurrency control.

**Properties**:

- `Id` (Guid, required, unique): Unique identifier for the deck
- `RemainingCards` (List<Card>, required): Ordered list of cards still in the deck (not drawn)
- `Version` (int, required): Version number for optimistic locking (starts at 1, incremented on each modification)
- `CreatedAt` (DateTime, required): UTC timestamp when deck was created
- `LastAccessedAt` (DateTime, required): UTC timestamp of last operation (for expiration tracking)

**Validation Rules**:

- Id must be a valid non-empty Guid
- RemainingCards can be empty (0 cards) but never null
- Version must be positive integer
- CreatedAt and LastAccessedAt must be UTC timestamps

**State Transitions**:

```
[Created] → RemainingCards = 52 shuffled cards, Version = 1
    ↓ DrawCards
[Partially Drawn] → RemainingCards = 52 - drawn count, Version++
    ↓ DrawCards (until empty)
[Empty] → RemainingCards = 0, Version++
    ↓ Reshuffle
[Reshuffled] → RemainingCards shuffled, Version++
    ↓ Delete
[Deleted] → Removed from storage
```

**Relationships**:

- Contains 0-52 Cards (composition)
- Independent from other Decks (no relationships between decks)

**Concurrency Control**:

- Version field incremented on every mutation (draw, reshuffle)
- Optimistic locking pattern: compare version before update, fail if changed
- Client receives 409 Conflict if version mismatch detected

**Expiration Logic**:

- Background service checks `LastAccessedAt` every 5 minutes
- Decks with `LastAccessedAt` > 1 hour ago are deleted
- Any operation updates `LastAccessedAt` to current UTC time

**Implementation Notes**:

```csharp
public class Deck
{
    public Guid Id { get; init; }
    public List<Card> RemainingCards { get; private set; } = new();
    public int Version { get; private set; } = 1;
    public DateTime CreatedAt { get; init; }
    public DateTime LastAccessedAt { get; set; }

    // Factory method
    public static Deck CreateNew()
    {
        var deck = new Deck
        {
            Id = Guid.NewGuid(),
            RemainingCards = Card.GenerateStandardDeck(),
            CreatedAt = DateTime.UtcNow,
            LastAccessedAt = DateTime.UtcNow
        };

        ShuffleCards(deck.RemainingCards);
        return deck;
    }

    // Draw cards with version increment
    public List<Card> DrawCards(int count)
    {
        if (count > RemainingCards.Count)
            throw new InvalidOperationException($"Cannot draw {count} cards, only {RemainingCards.Count} remaining");

        var drawn = RemainingCards.Take(count).ToList();
        RemainingCards = RemainingCards.Skip(count).ToList();
        Version++;
        LastAccessedAt = DateTime.UtcNow;
        return drawn;
    }

    // Reshuffle remaining cards
    public void Reshuffle()
    {
        ShuffleCards(RemainingCards);
        Version++;
        LastAccessedAt = DateTime.UtcNow;
    }

    private static void ShuffleCards(List<Card> cards)
    {
        // Fisher-Yates shuffle implementation
        int n = cards.Count;
        while (n > 1)
        {
            n--;
            int k = System.Security.Cryptography.RandomNumberGenerator.GetInt32(n + 1);
            (cards[k], cards[n]) = (cards[n], cards[k]);
        }
    }
}
```

---

### DrawOperation (Conceptual Entity)

Represents a request to draw cards from a deck. Not persisted as entity, but represents operation semantics.

**Properties**:

- `DeckId` (Guid, required): Which deck to draw from
- `Count` (int, required): How many cards to draw (0-52)

**Validation Rules**:

- DeckId must reference an existing, non-expired deck
- Count must be >= 0 (0 is valid per spec, returns empty list)
- Count must be <= remaining cards in deck (or return 422 error)

**Operation Semantics**:

- Atomically removes `Count` cards from deck
- Returns drawn cards to client
- Updates deck version and last accessed timestamp
- Uses optimistic locking to prevent concurrent draw conflicts

---

## Data Transfer Objects (DTOs)

### DeckResponse

API response for deck queries (GET /api/decks/{id}).

```csharp
public record DeckResponse(
    Guid Id,
    int RemainingCount,
    IReadOnlyList<CardDto> RemainingCards
);
```

---

### CreateDeckResponse

API response for deck creation (POST /api/decks).

```csharp
public record CreateDeckResponse(
    Guid DeckId,
    int RemainingCount,
    DateTime CreatedAt
);
```

---

### DrawRequest

API request for drawing cards (POST /api/decks/{id}/draw).

```csharp
public record DrawRequest
{
    [Range(0, 52, ErrorMessage = "Count must be between 0 and 52")]
    public int Count { get; init; }
}
```

---

### DrawResponse

API response for draw operation (POST /api/decks/{id}/draw).

```csharp
public record DrawResponse(
    IReadOnlyList<CardDto> DrawnCards,
    int RemainingCount
);
```

---

### CardDto

DTO for card representation in API responses.

```csharp
public record CardDto(string Suit, string Rank);
```

---

### ErrorResponse

Standard error response format.

```csharp
public record ErrorResponse(
    string Code,
    string Message,
    Dictionary<string, string[]>? Details = null
);
```

**Error Codes**:

- `DECK_NOT_FOUND`: Deck ID doesn't exist or has expired
- `INSUFFICIENT_CARDS`: Not enough cards in deck for draw request
- `CONCURRENT_MODIFICATION`: Optimistic locking failure, retry required
- `VALIDATION_ERROR`: Input validation failed
- `INTERNAL_ERROR`: Unexpected server error

---

## Entity Relationship Diagram

```
┌─────────────────────────────────────┐
│            Deck                     │
├─────────────────────────────────────┤
│ + Id: Guid                          │
│ + RemainingCards: List<Card>        │
│ + Version: int                      │
│ + CreatedAt: DateTime               │
│ + LastAccessedAt: DateTime          │
├─────────────────────────────────────┤
│ + CreateNew(): Deck                 │
│ + DrawCards(count): List<Card>      │
│ + Reshuffle(): void                 │
└─────────────────┬───────────────────┘
                  │ 1
                  │ contains
                  │ 0..52
                  ↓
         ┌────────────────────┐
         │       Card         │
         ├────────────────────┤
         │ + Suit: string     │
         │ + Rank: string     │
         └────────────────────┘
```

---

## Storage Schema

**In-Memory Storage**: `ConcurrentDictionary<Guid, Deck>`

**Key**: `Deck.Id` (Guid)  
**Value**: `Deck` instance with all properties

**Indexes**: None (simple dictionary lookup by ID)

**Concurrency**: Optimistic locking via `Deck.Version` field with `TryUpdate` atomic operation

**Expiration**: Background service periodically scans all decks, removes where `LastAccessedAt` > 1 hour

---

## Validation Summary

| Entity/DTO    | Field          | Validation Rule                         |
| ------------- | -------------- | --------------------------------------- |
| Card          | Suit           | One of: Hearts, Diamonds, Clubs, Spades |
| Card          | Rank           | One of: Ace, 2-10, Jack, Queen, King    |
| Deck          | Id             | Non-empty Guid                          |
| Deck          | RemainingCards | Not null, 0-52 cards                    |
| Deck          | Version        | Positive integer                        |
| DrawRequest   | Count          | Range 0-52                              |
| DrawOperation | Count          | <= RemainingCards.Count                 |

---

## State Machine: Deck Lifecycle

```
   [Create Deck]
        ↓
    ┌───────┐
    │ Fresh │ (52 cards)
    └───┬───┘
        │
        │ DrawCards(n where n < 52)
        ↓
  ┌─────────────┐
  │ Partial     │ (1-51 cards)
  │             │←──────┐
  └──┬────┬─────┘       │
     │    │             │
     │    │ Reshuffle   │
     │    └─────────────┘
     │
     │ DrawCards(remaining)
     ↓
  ┌──────┐
  │ Empty│ (0 cards)
  └──┬───┘
     │
     │ Reshuffle (stays at 0) or Delete
     ↓
  [Removed]
```

**Transitions**:

- Create → Fresh: Initialize with 52 shuffled cards
- Fresh/Partial → Partial: Draw some cards
- Partial → Empty: Draw all remaining cards
- Partial → Partial: Reshuffle remaining cards
- Any → Removed: Delete operation or 1-hour expiration
