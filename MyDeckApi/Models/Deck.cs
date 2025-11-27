using System.Security.Cryptography;

namespace MyDeckApi.Models;

/// <summary>
/// Represents a deck of playing cards with state management
/// </summary>
public class Deck
{
    /// <summary>
    /// Unique identifier for the deck
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// List of remaining cards in the deck
    /// </summary>
    public List<Card> RemainingCards { get; private set; }

    /// <summary>
    /// Version number for optimistic concurrency control
    /// </summary>
    public int Version { get; private set; }

    /// <summary>
    /// Timestamp when the deck was created
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Timestamp when the deck was last accessed
    /// </summary>
    public DateTime LastAccessedAt { get; private set; }

    private Deck()
    {
        RemainingCards = new List<Card>();
    }

    /// <summary>
    /// Creates a new shuffled deck with 52 cards
    /// </summary>
    /// <returns>A new Deck instance with shuffled cards</returns>
    public static Deck CreateNew()
    {
        var deck = new Deck
        {
            Id = Guid.NewGuid(),
            RemainingCards = Card.GenerateStandardDeck(),
            Version = 1,
            CreatedAt = DateTime.UtcNow,
            LastAccessedAt = DateTime.UtcNow
        };

        deck.Shuffle();
        return deck;
    }

    /// <summary>
    /// Draws a specified number of cards from the deck
    /// </summary>
    /// <param name="count">Number of cards to draw</param>
    /// <returns>List of drawn cards</returns>
    /// <exception cref="InvalidOperationException">Thrown when requesting more cards than available</exception>
    public List<Card> DrawCards(int count)
    {
        if (count < 0)
        {
            throw new ArgumentException("Count cannot be negative", nameof(count));
        }

        if (count > RemainingCards.Count)
        {
            throw new InvalidOperationException($"Cannot draw {count} cards. Only {RemainingCards.Count} cards remaining.");
        }

        var drawnCards = RemainingCards.Take(count).ToList();
        RemainingCards = RemainingCards.Skip(count).ToList();

        Version++;
        LastAccessedAt = DateTime.UtcNow;

        return drawnCards;
    }

    /// <summary>
    /// Reshuffles all 52 cards back into the deck
    /// </summary>
    public void Reshuffle()
    {
        RemainingCards = Card.GenerateStandardDeck();
        Shuffle();

        Version++;
        LastAccessedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the last accessed timestamp (for queries that don't modify the deck)
    /// </summary>
    public void Touch()
    {
        LastAccessedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Shuffles the remaining cards using Fisher-Yates algorithm with cryptographic RNG
    /// </summary>
    private void Shuffle()
    {
        var n = RemainingCards.Count;
        for (int i = n - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(0, i + 1);
            (RemainingCards[i], RemainingCards[j]) = (RemainingCards[j], RemainingCards[i]);
        }
    }
}
