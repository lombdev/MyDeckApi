# Feature Specification: Deck API

**Feature Branch**: `001-deck-api`  
**Created**: November 27, 2025  
**Status**: Draft  
**Input**: User description: "Build a web API that provides access to a standard 52-card deck. The API should allow clients to: request a fresh shuffled deck, returning a deck identifier; draw one or more cards from a deck by deck identifier; return the remaining cards in the deck; optionally reshuffle a deck or discard a deck. The deck must maintain state across draws until discarded or reshuffled."

## Clarifications

### Session 2025-11-27

- Q: When a client queries the remaining cards in a deck (User Story 3), should the API return just the count, or should it also include the list of remaining cards? → A: Return both count and full list of remaining cards
- Q: What should be the automatic expiration time for inactive decks before they are removed from the system? → A: 1 hour
- Q: What should happen when a client requests to draw 0 cards from a deck? → A: Return success with empty card list and unchanged deck state
- Q: When multiple concurrent draw requests are made on the same deck, how should the system handle race conditions to ensure no duplicate cards are returned? → A: Optimistic locking with retry - Version-based conflict detection
- Q: Should deck state be persisted to survive server restarts, or is in-memory storage sufficient where decks are lost on restart? → A: In-memory storage only - Decks lost on server restart

## User Scenarios & Testing _(mandatory)_

### User Story 1 - Create New Shuffled Deck (Priority: P1)

A client application needs a fresh shuffled deck to start a card game session. The client requests a new deck and receives a unique identifier to reference this deck in subsequent operations.

**Why this priority**: This is the foundational operation - without the ability to create a deck, no other operations are possible. It represents the minimum viable product.

**Independent Test**: Can be fully tested by making a single API request to create a deck and verifying that a unique deck identifier is returned and the deck contains exactly 52 cards in randomized order.

**Acceptance Scenarios**:

1. **Given** no existing deck, **When** client requests a new shuffled deck, **Then** system returns a unique deck identifier and the deck contains all 52 cards in random order
2. **Given** an existing deck, **When** client requests another new shuffled deck, **Then** system creates a separate deck with its own unique identifier independent of the first deck
3. **Given** a request for a new deck, **When** multiple clients request decks simultaneously, **Then** each client receives a unique deck identifier

---

### User Story 2 - Draw Cards from Deck (Priority: P1)

A client needs to draw one or more cards from their deck to distribute to players or reveal cards during gameplay. The deck state must persist between draws, removing drawn cards from the available pool.

**Why this priority**: Drawing cards is the primary interaction with a deck and essential for any card game functionality. Together with Story 1, this forms a complete minimal card deck system.

**Independent Test**: Can be fully tested by creating a deck, drawing cards one or more at a time, and verifying that each card is unique, not repeated in subsequent draws, and the remaining count decreases correctly.

**Acceptance Scenarios**:

1. **Given** a deck with 52 cards, **When** client draws 1 card, **Then** system returns the card details and deck has 51 cards remaining
2. **Given** a deck with 52 cards, **When** client draws 5 cards, **Then** system returns 5 unique cards and deck has 47 cards remaining
3. **Given** a deck with 2 cards remaining, **When** client draws 1 card, **Then** system returns the card and deck has 1 card remaining
4. **Given** a deck with 1 card remaining, **When** client draws 1 card, **Then** system returns the final card and deck has 0 cards remaining
5. **Given** an empty deck (0 cards), **When** client attempts to draw a card, **Then** system returns an error indicating no cards are available
6. **Given** a deck with 5 cards remaining, **When** client attempts to draw 10 cards, **Then** system returns an error indicating insufficient cards available
7. **Given** a deck with any number of cards, **When** client requests to draw 0 cards, **Then** system returns success with an empty card list and deck state remains unchanged

---

### User Story 3 - Check Remaining Cards (Priority: P2)

A client needs to know how many cards remain in their deck and view the complete list of remaining cards without drawing them. This allows game logic to make decisions based on deck state and enables features like game state reconstruction or specific rule validation.

**Why this priority**: This provides visibility into deck state and supports common game scenarios like checking if enough cards exist before drawing. It enhances the API but isn't required for basic functionality.

**Independent Test**: Can be fully tested by creating a deck, optionally drawing some cards, then requesting the remaining cards and verifying the response includes both the correct count and the complete list of remaining cards.

**Acceptance Scenarios**:

1. **Given** a newly created deck, **When** client requests remaining cards, **Then** system returns count of 52 and lists all 52 remaining cards
2. **Given** a deck with 30 cards remaining after previous draws, **When** client requests remaining cards, **Then** system returns count of 30 and lists those specific 30 cards
3. **Given** an empty deck, **When** client requests remaining cards, **Then** system returns count of 0 and an empty list

---

### User Story 4 - Reshuffle Existing Deck (Priority: P3)

A client needs to reshuffle all remaining cards in their deck back into a randomized order without creating a new deck. This allows reusing the same deck identifier while resetting the card order.

**Why this priority**: This is a convenience feature for specific game types that need to reshuffle mid-game. Most games can create a new deck instead, making this lower priority.

**Independent Test**: Can be fully tested by creating a deck, drawing some cards, requesting a reshuffle, then verifying the remaining cards are in a new random order and drawn cards are not restored.

**Acceptance Scenarios**:

1. **Given** a deck with 40 cards remaining after draws, **When** client requests reshuffle, **Then** system randomizes the order of the 40 remaining cards without restoring drawn cards
2. **Given** a newly created unused deck, **When** client requests reshuffle, **Then** system re-randomizes all 52 cards
3. **Given** an empty deck, **When** client requests reshuffle, **Then** system returns an error or confirms no cards to shuffle

---

### User Story 5 - Discard Deck (Priority: P3)

A client needs to explicitly discard a deck when the game session ends to free up resources and ensure the deck identifier cannot be used for future operations.

**Why this priority**: This is a cleanup operation that prevents resource accumulation. While important for production systems, basic functionality works without explicit discard if using automatic expiration strategies.

**Independent Test**: Can be fully tested by creating a deck, discarding it, then attempting to use the deck identifier and verifying it returns an error.

**Acceptance Scenarios**:

1. **Given** an active deck, **When** client discards the deck, **Then** system removes the deck and confirms successful discard
2. **Given** a discarded deck, **When** client attempts to draw cards using the old identifier, **Then** system returns an error indicating deck not found
3. **Given** an already discarded deck, **When** client attempts to discard it again, **Then** system returns an error indicating deck not found

---

### Edge Cases

- What happens when a client tries to access a deck with an invalid or non-existent identifier?
- What happens when a client tries to draw more cards than remain in the deck?
- What happens when multiple concurrent draw requests are made on the same deck? (System uses optimistic locking with version-based conflict detection; conflicting operations are rejected and clients must retry)
- How does the system handle deck state if a client abandons a deck without explicitly discarding it? (Decks automatically expire after 1 hour of inactivity)
- What happens when a client requests to draw 0 cards? (Returns success with empty card list and unchanged deck state)
- What is the maximum lifetime of a deck before automatic expiration? (1 hour of inactivity)

## Requirements _(mandatory)_

### Functional Requirements

- **FR-001**: System MUST generate a standard 52-card deck containing all combinations of 4 suits (hearts, diamonds, clubs, spades) and 13 ranks (Ace, 2-10, Jack, Queen, King)
- **FR-002**: System MUST shuffle cards into random order when creating a new deck
- **FR-003**: System MUST generate a unique identifier for each newly created deck
- **FR-004**: System MUST allow clients to draw one or more cards from a deck by providing the deck identifier and requested card count
- **FR-005**: System MUST remove drawn cards from the deck's available card pool permanently (until reshuffled or deck recreated)
- **FR-006**: System MUST maintain accurate count of remaining cards after each draw operation
- **FR-007**: System MUST prevent drawing more cards than currently remain in the deck
- **FR-007a**: System MUST accept requests to draw 0 cards, returning success with an empty card list without modifying deck state
- **FR-008**: System MUST allow clients to query the remaining cards in a deck by deck identifier, returning both the count and the complete list of remaining cards
- **FR-009**: System MUST allow clients to reshuffle the remaining cards in a deck without restoring previously drawn cards
- **FR-010**: System MUST allow clients to explicitly discard a deck, removing it from the system
- **FR-011**: System MUST return appropriate error responses when clients attempt operations on non-existent or invalid deck identifiers
- **FR-012**: System MUST persist deck state across multiple API calls until the deck is discarded or reshuffled
- **FR-013**: System MUST ensure that concurrent draw operations on the same deck do not result in duplicate cards being returned, using optimistic locking with version-based conflict detection to reject conflicting operations
- **FR-014**: System MUST represent each card with its suit and rank information in API responses
- **FR-015**: System MUST handle deck state management for multiple concurrent active decks from different clients

### Key Entities

- **Deck**: Represents a complete 52-card deck instance with a unique identifier, collection of cards, current state (cards remaining vs drawn), and creation timestamp. Each deck maintains independent state from other decks.
- **Card**: Represents a single playing card with a suit (hearts, diamonds, clubs, spades) and rank (Ace, 2-10, Jack, Queen, King). Cards are removed from the deck's available pool when drawn.
- **Draw Operation**: Represents a request to remove one or more cards from a deck, returning the drawn cards to the client and updating the deck state.

## Success Criteria _(mandatory)_

### Measurable Outcomes

- **SC-001**: Clients can create a new shuffled deck and receive a unique identifier in under 500 milliseconds
- **SC-002**: Clients can draw cards from a deck and receive results in under 300 milliseconds per operation
- **SC-003**: System maintains correct deck state across 100 consecutive draw operations without returning duplicate cards or incorrect remaining counts
- **SC-004**: System successfully handles 100 concurrent active decks without state corruption or performance degradation
- **SC-005**: 100% of draw operations respect deck boundaries (cannot draw more cards than available)
- **SC-006**: Deck state persists correctly across API calls for the lifetime of the deck within a server session
- **SC-007**: All deck operations return appropriate success or error responses with clear information for debugging
- **SC-008**: Shuffled decks demonstrate randomness (no two consecutively created decks have identical card orders)

### Non-Functional Requirements

- **NFR-001**: Deck state is stored in-memory only and does not survive server restarts; clients must create new decks after restart
- **NFR-002**: Decks automatically expire and are removed from memory after 1 hour of inactivity

## Assumptions

- **A-001**: Deck identifiers will be generated using standard UUID or similar unique identifier mechanisms
- **A-002**: Deck state will be stored in-memory only with optimistic locking (version numbers or timestamps) for concurrency control; decks are lost on server restart
- **A-003**: The standard 52-card deck definition follows common playing card conventions (no jokers unless explicitly requested)
- **A-004**: Card suit and rank representation will use standard naming conventions (not implementation-specific)
- **A-005**: Shuffling will use cryptographically secure or statistically sound random number generation
- **A-006**: Decks automatically expire after 1 hour of inactivity to prevent indefinite resource accumulation, though explicit discard is preferred
- **A-007**: API will be RESTful or similar architectural style but specific protocol details are implementation decisions
- **A-008**: Authentication and authorization are handled separately from this feature specification
- **A-009**: Rate limiting and abuse prevention are handled at the API gateway or infrastructure level

## Dependencies

- None identified - this is a standalone feature

## Scope Boundaries

### In Scope

- Managing standard 52-card deck operations (create, draw, query, reshuffle, discard)
- Maintaining accurate deck state across operations
- Supporting multiple concurrent decks
- Basic error handling for invalid operations

### Out of Scope

- Custom deck configurations (e.g., multiple decks combined, custom card sets, jokers)
- Game-specific logic (scoring, hand evaluation, player management)
- User authentication and authorization
- Deck sharing between multiple users
- Deck history or audit logging beyond basic state management
- Undo/redo operations for draws
- Advanced shuffle algorithms or shuffle preferences
- Card images or visual representations
