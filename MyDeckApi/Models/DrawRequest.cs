using System.ComponentModel.DataAnnotations;

namespace MyDeckApi.Models;

/// <summary>
/// Request DTO for drawing cards from a deck
/// </summary>
public class DrawRequest
{
    /// <summary>
    /// Number of cards to draw from the deck
    /// </summary>
    [Required]
    [Range(0, 52, ErrorMessage = "Count must be between 0 and 52")]
    public int Count { get; set; }
}
