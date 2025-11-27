namespace MyDeckApi.Models;

/// <summary>
/// Response DTO for draw card operations
/// </summary>
public class DrawResponse
{
    /// <summary>
    /// List of cards that were drawn
    /// </summary>
    public List<CardDto> Cards { get; set; } = new();
}
