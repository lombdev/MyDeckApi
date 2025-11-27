namespace MyDeckApi.Models;

/// <summary>
/// Response DTO for deck queries
/// </summary>
public class DeckResponse
{
    /// <summary>
    /// The unique identifier of the deck
    /// </summary>
    public Guid DeckId { get; set; }

    /// <summary>
    /// Number of cards remaining in the deck
    /// </summary>
    public int Remaining { get; set; }

    /// <summary>
    /// List of remaining cards in the deck
    /// </summary>
    public List<CardDto> Cards { get; set; } = new();
}
