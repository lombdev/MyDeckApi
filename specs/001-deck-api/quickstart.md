# Quickstart Guide: Deck API

**Purpose**: Get developers up and running with the Deck API in under 10 minutes  
**Target Audience**: Developers setting up local development environment  
**Last Updated**: 2025-11-27

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- IDE: Visual Studio 2022, VS Code, or Rider
- Terminal/PowerShell for command-line operations
- (Optional) [Postman](https://www.postman.com/) or similar API client for testing

---

## Quick Setup (5 minutes)

### 1. Clone and Navigate to Repository

```powershell
cd c:\Users\Nearport\source\repos\MyDeckApi
git checkout 001-deck-api
```

### 2. Build the Project

```powershell
dotnet build
```

Expected output: `Build succeeded`

### 3. Run the API

```powershell
dotnet run --project MyDeckApi
```

Expected output:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
      Now listening on: https://localhost:5001
```

### 4. Access Swagger UI

Open browser to: `https://localhost:5001/swagger`

You should see the interactive API documentation with all 5 endpoints.

---

## Testing the API (5 minutes)

### Using Swagger UI

1. **Create a Deck**

   - Expand `POST /api/decks`
   - Click "Try it out"
   - Click "Execute"
   - Copy the `deckId` from the response

2. **Get Deck Details**

   - Expand `GET /api/decks/{deckId}`
   - Click "Try it out"
   - Paste the `deckId` from step 1
   - Click "Execute"
   - Verify you see 52 cards listed

3. **Draw Cards**

   - Expand `POST /api/decks/{deckId}/draw`
   - Click "Try it out"
   - Paste the `deckId`
   - Set `count` to `5`
   - Click "Execute"
   - Verify you receive 5 cards and `remainingCount` is 47

4. **Reshuffle**

   - Expand `PUT /api/decks/{deckId}/reshuffle`
   - Click "Try it out"
   - Paste the `deckId`
   - Click "Execute"
   - Verify success message

5. **Delete Deck**
   - Expand `DELETE /api/decks/{deckId}`
   - Click "Try it out"
   - Paste the `deckId`
   - Click "Execute"
   - Verify 204 No Content response

### Using cURL (PowerShell)

```powershell
# Create a deck
$response = Invoke-RestMethod -Uri "https://localhost:5001/api/decks" -Method POST -SkipCertificateCheck
$deckId = $response.deckId
Write-Host "Created deck: $deckId"

# Get deck details
$deck = Invoke-RestMethod -Uri "https://localhost:5001/api/decks/$deckId" -SkipCertificateCheck
Write-Host "Remaining cards: $($deck.remainingCount)"

# Draw 5 cards
$drawResult = Invoke-RestMethod -Uri "https://localhost:5001/api/decks/$deckId/draw" `
    -Method POST `
    -ContentType "application/json" `
    -Body '{"count":5}' `
    -SkipCertificateCheck
Write-Host "Drew $($drawResult.drawnCards.Count) cards. Remaining: $($drawResult.remainingCount)"

# Reshuffle
Invoke-RestMethod -Uri "https://localhost:5001/api/decks/$deckId/reshuffle" -Method PUT -SkipCertificateCheck

# Delete deck
Invoke-RestMethod -Uri "https://localhost:5001/api/decks/$deckId" -Method DELETE -SkipCertificateCheck
Write-Host "Deck deleted"
```

---

## Running Tests

### Run All Tests

```powershell
dotnet test
```

### Run Specific Test Category

```powershell
# Unit tests only
dotnet test --filter Category=Unit

# Integration tests only
dotnet test --filter Category=Integration
```

### Run with Code Coverage

```powershell
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

---

## Project Structure Overview

```
MyDeckApi/
├── Controllers/
│   └── DecksController.cs       # All 5 REST endpoints
├── Models/
│   ├── Deck.cs                  # Domain model with concurrency control
│   ├── Card.cs                  # Card entity
│   └── *Response.cs / *Request.cs  # API DTOs
├── Services/
│   ├── DeckService.cs           # Business logic & in-memory storage
│   └── DeckExpirationService.cs # Background expiration task
└── Program.cs                   # App entry point

tests/
├── Unit/
│   └── DeckServiceTests.cs      # Unit tests for service logic
└── Integration/
    └── DecksApiTests.cs         # End-to-end API tests
```

---

## Key Endpoints

| Method | Endpoint                    | Description                        |
| ------ | --------------------------- | ---------------------------------- |
| POST   | `/api/decks`                | Create new shuffled deck           |
| GET    | `/api/decks/{id}`           | Get deck details & remaining cards |
| POST   | `/api/decks/{id}/draw`      | Draw cards from deck               |
| PUT    | `/api/decks/{id}/reshuffle` | Reshuffle remaining cards          |
| DELETE | `/api/decks/{id}`           | Delete deck                        |

---

## Configuration

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "DeckSettings": {
    "ExpirationMinutes": 60,
    "CleanupIntervalMinutes": 5
  }
}
```

### Environment Variables (optional)

```powershell
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:ASPNETCORE_URLS="https://localhost:5001;http://localhost:5000"
```

---

## Common Issues & Solutions

### Issue: Certificate trust errors in browser

**Solution**: Trust the development certificate

```powershell
dotnet dev-certs https --trust
```

### Issue: Port already in use

**Solution**: Change port in `appsettings.json` or via environment variable

```powershell
$env:ASPNETCORE_URLS="https://localhost:5002"
dotnet run
```

### Issue: Tests fail with "Deck not found"

**Cause**: In-memory storage is cleared between test runs  
**Solution**: Each test should create its own deck and clean up after

### Issue: Concurrent modification errors during testing

**Expected behavior**: This is the optimistic locking working correctly  
**Solution**: Implement retry logic in client code when receiving 409 Conflict

---

## Development Workflow

### 1. Make Changes

Edit code in your IDE (e.g., modify `DeckService.cs`)

### 2. Run Tests

```powershell
dotnet test
```

Ensure all tests pass before committing.

### 3. Check Code Quality

```powershell
# Build with warnings as errors
dotnet build /p:TreatWarningsAsErrors=true

# Run code analysis
dotnet format --verify-no-changes
```

### 4. Manual Testing

Start the API and test via Swagger or cURL.

### 5. Commit Changes

```powershell
git add .
git commit -m "feat: add deck reshuffle optimization"
```

---

## API Behavior Notes

### Deck Expiration

- Decks automatically expire after 1 hour of inactivity
- Background service runs every 5 minutes to clean up
- Any operation updates `LastAccessedAt` timestamp

### Concurrency Control

- Uses optimistic locking with version numbers
- Concurrent draws on same deck will result in 409 Conflict for second request
- Clients should implement retry logic (with exponential backoff recommended)

### Drawing 0 Cards

- Valid operation per specification
- Returns empty array and does not modify deck state
- Still updates `LastAccessedAt` timestamp

### Reshuffling Empty Deck

- Returns 422 Unprocessable Entity
- Client should check remaining count before reshuffling

---

## Next Steps

1. ✅ API running locally
2. ✅ Tests passing
3. 📋 Read [data-model.md](./data-model.md) for entity details
4. 📋 Review [contracts/](./contracts/) for API specifications
5. 📋 See [plan.md](./plan.md) for implementation approach
6. 🚀 Ready to implement? See [tasks.md](./tasks.md) for step-by-step guide

---

## Support

**Documentation**:

- Feature Spec: [spec.md](./spec.md)
- Implementation Plan: [plan.md](./plan.md)
- API Contracts: [contracts/](./contracts/)

**Troubleshooting**:

- Check application logs in console output
- Enable verbose logging: Set `Logging:LogLevel:Default` to `Debug` in `appsettings.Development.json`
- Review integration test failures for endpoint-specific issues

**Need Help?**:

- Review constitution: `.specify/memory/constitution.md`
- Check research notes: [research.md](./research.md)
