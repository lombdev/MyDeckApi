namespace MyDeckApi.Models;

/// <summary>
/// Represents a playing card with a suit and rank
/// </summary>
/// <param name="Suit">The suit of the card (Hearts, Diamonds, Clubs, Spades)</param>
/// <param name="Rank">The rank of the card (Ace, 2-10, Jack, Queen, King)</param>
public record Card(string Suit, string Rank)
{
    /// <summary>
    /// Generates a standard 52-card deck
    /// </summary>
    /// <returns>A list of 52 cards in a predictable order</returns>
    public static List<Card> GenerateStandardDeck()
    {
        var suits = new[] { "Hearts", "Diamonds", "Clubs", "Spades" };
        var ranks = new[] { "Ace", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King" };

        var deck = new List<Card>();
        foreach (var suit in suits)
        {
            foreach (var rank in ranks)
            {
                deck.Add(new Card(suit, rank));
            }
        }

        return deck;
    }
}
