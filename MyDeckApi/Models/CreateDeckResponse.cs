namespace MyDeckApi.Models;

/// <summary>
/// Response DTO for deck creation
/// </summary>
public class CreateDeckResponse
{
    /// <summary>
    /// The unique identifier of the created deck
    /// </summary>
    public Guid DeckId { get; set; }

    /// <summary>
    /// Number of cards remaining in the deck
    /// </summary>
    public int Remaining { get; set; }
}
