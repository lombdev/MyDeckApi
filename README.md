# My Deck API

A .NET 8 Web API that provides access to a standard 52-card deck with operations to create shuffled decks, draw cards, query remaining cards, reshuffle, and discard decks.

## Features

- **Create Deck**: Generate a new shuffled 52-card deck
- **Draw Cards**: Draw any number of cards from a deck (0-52)
- **Query Deck**: Get information about remaining cards in a deck
- **Reshuffle**: Restore all 52 cards and shuffle the deck
- **Delete Deck**: Remove a deck from the system
- **Auto-Expiration**: Decks automatically expire after 1 hour of inactivity
- **Concurrency Control**: Optimistic locking prevents race conditions

## Tech Stack

- **.NET 8** - Modern, high-performance framework
- **ASP.NET Core** - Controller-based REST API
- **In-Memory Storage** - ConcurrentDictionary for state management
- **Fisher-Yates Shuffle** - Cryptographically secure random shuffling
- **xUnit + FluentAssertions** - Comprehensive test coverage (31 tests)
- **Swagger/OpenAPI** - Interactive API documentation

## Quick Start

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the API

```powershell
# Clone or navigate to the repository
cd MyDeckApi

# Run the application
dotnet run --project MyDeckApi/MyDeckApi.csproj

# API will be available at http://localhost:5000
# Swagger UI: http://localhost:5000/swagger
```

### Run Tests

```powershell
# Run all tests
dotnet test tests/MyDeckApi.Tests/MyDeckApi.Tests.csproj

# Run with detailed output
dotnet test tests/MyDeckApi.Tests/MyDeckApi.Tests.csproj --logger:"console;verbosity=normal"
```

## API Endpoints

### Create Deck

```http
POST /api/decks
```

**Response**: `201 Created`

```json
{
  "deckId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "remaining": 52
}
```

### Get Deck

```http
GET /api/decks/{id}
```

**Response**: `200 OK`

```json
{
  "deckId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "remaining": 52,
  "cards": [
    { "suit": "Hearts", "rank": "Ace" },
    { "suit": "Spades", "rank": "King" }
    // ... 50 more cards
  ]
}
```

### Draw Cards

```http
POST /api/decks/{id}/draw
Content-Type: application/json

{
  "count": 5
}
```

**Response**: `200 OK`

```json
{
  "cards": [
    { "suit": "Hearts", "rank": "Ace" },
    { "suit": "Spades", "rank": "King" },
    { "suit": "Diamonds", "rank": "Queen" },
    { "suit": "Clubs", "rank": "Jack" },
    { "suit": "Hearts", "rank": "10" }
  ]
}
```

### Reshuffle Deck

```http
PUT /api/decks/{id}/reshuffle
```

**Response**: `200 OK`

### Delete Deck

```http
DELETE /api/decks/{id}
```

**Response**: `204 No Content`

## Example Usage (PowerShell)

```powershell
# Create a deck
$deck = Invoke-RestMethod -Method POST -Uri "http://localhost:5000/api/decks"
$deckId = $deck.deckId
Write-Host "Created deck: $deckId"

# Draw 5 cards
$drawn = Invoke-RestMethod -Method POST -Uri "http://localhost:5000/api/decks/$deckId/draw" `
  -ContentType "application/json" -Body '{"count":5}'
Write-Host "Drew $($drawn.cards.Count) cards"

# Query the deck
$info = Invoke-RestMethod -Uri "http://localhost:5000/api/decks/$deckId"
Write-Host "Remaining cards: $($info.remaining)"

# Reshuffle
Invoke-RestMethod -Method PUT -Uri "http://localhost:5000/api/decks/$deckId/reshuffle"
Write-Host "Deck reshuffled"

# Delete
Invoke-RestMethod -Method DELETE -Uri "http://localhost:5000/api/decks/$deckId"
Write-Host "Deck deleted"
```

## Configuration

Edit `appsettings.json` to customize deck expiration settings:

```json
{
  "DeckSettings": {
    "ExpirationCheckIntervalMinutes": 5,
    "DeckLifetimeMinutes": 60
  }
}
```

## Project Structure

```
MyDeckApi/
├── Controllers/
│   └── DecksController.cs       # REST API endpoints
├── Models/
│   ├── Card.cs                  # Card record
│   ├── Deck.cs                  # Deck class with shuffle logic
│   └── *Dto.cs                  # Data transfer objects
├── Services/
│   ├── IDeckService.cs          # Service interface
│   ├── DeckService.cs           # In-memory deck management
│   └── DeckExpirationService.cs # Background expiration service
└── Program.cs                   # Application startup

tests/MyDeckApi.Tests/
├── Integration/
│   ├── CreateDeckTests.cs       # 6 tests
│   ├── DrawCardsTests.cs        # 9 tests
│   ├── GetDeckTests.cs          # 4 tests
│   ├── ReshuffleDeckTests.cs    # 5 tests
│   ├── DeleteDeckTests.cs       # 4 tests
│   └── EndToEndTests.cs         # 2 tests
```

## Test Coverage

- **31 passing tests** across all endpoints
- **Integration tests** verify API behavior end-to-end
- **Edge cases** covered: concurrency, empty decks, invalid requests
- **End-to-end tests** validate complete workflows

## Architecture Decisions

### Concurrency

- **Optimistic locking** with version tracking
- **ConcurrentDictionary** for thread-safe storage
- Returns `409 Conflict` on concurrent modifications

### Shuffling

- **Fisher-Yates algorithm** for uniform distribution
- **Cryptographic RNG** (`RandomNumberGenerator`) for unpredictability
- Guarantees every permutation has equal probability

### Expiration

- **Background service** (`IHostedService`) with `PeriodicTimer`
- Checks every 5 minutes, removes decks inactive for 1 hour
- Prevents memory leaks from abandoned decks

### API Design

- **RESTful** endpoints following HTTP conventions
- **Idempotent** DELETE (always returns 204)
- **Detailed error responses** with appropriate status codes
- **Swagger documentation** for discoverability

## Error Handling

| Status Code                 | Scenario                                                  |
| --------------------------- | --------------------------------------------------------- |
| `200 OK`                    | Successful GET, draw, or reshuffle                        |
| `201 Created`               | Deck created successfully                                 |
| `204 No Content`            | Deck deleted                                              |
| `400 Bad Request`           | Invalid request (e.g., drawing more cards than available) |
| `404 Not Found`             | Deck not found                                            |
| `409 Conflict`              | Concurrent modification detected                          |
| `500 Internal Server Error` | Unexpected error                                          |

## License

This project was created as part of the speckit implementation workflow demonstration.
