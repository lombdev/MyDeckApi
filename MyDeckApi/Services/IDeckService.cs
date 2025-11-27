using MyDeckApi.Models;

namespace MyDeckApi.Services;

/// <summary>
/// Service interface for deck management operations
/// </summary>
public interface IDeckService
{
    /// <summary>
    /// Creates a new shuffled deck
    /// </summary>
    /// <returns>The created deck</returns>
    Task<Deck> CreateDeckAsync();

    /// <summary>
    /// Retrieves a deck by its ID
    /// </summary>
    /// <param name="id">The deck identifier</param>
    /// <returns>The deck if found, null otherwise</returns>
    Task<Deck?> GetDeckAsync(Guid id);

    /// <summary>
    /// Draws cards from a deck
    /// </summary>
    /// <param name="id">The deck identifier</param>
    /// <param name="count">Number of cards to draw</param>
    /// <returns>List of drawn cards, or null if deck not found</returns>
    /// <exception cref="InvalidOperationException">Thrown when requesting more cards than available or on concurrent modification</exception>
    Task<List<Card>?> DrawCardsAsync(Guid id, int count);

    /// <summary>
    /// Reshuffles all 52 cards back into the deck
    /// </summary>
    /// <param name="id">The deck identifier</param>
    /// <returns>True if reshuffle succeeded, false if deck not found</returns>
    /// <exception cref="InvalidOperationException">Thrown on concurrent modification</exception>
    Task<bool> ReshuffleDeckAsync(Guid id);

    /// <summary>
    /// Deletes a deck
    /// </summary>
    /// <param name="id">The deck identifier</param>
    /// <returns>True if deletion succeeded, false if deck not found</returns>
    Task<bool> DeleteDeckAsync(Guid id);
}
