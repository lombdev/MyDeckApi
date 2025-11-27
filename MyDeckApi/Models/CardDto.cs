namespace MyDeckApi.Models;

/// <summary>
/// DTO representing a playing card in API responses
/// </summary>
public class CardDto
{
    /// <summary>
    /// The suit of the card
    /// </summary>
    public string Suit { get; set; } = string.Empty;

    /// <summary>
    /// The rank of the card
    /// </summary>
    public string Rank { get; set; } = string.Empty;

    public static CardDto FromCard(Card card) => new()
    {
        Suit = card.Suit,
        Rank = card.Rank
    };
}
