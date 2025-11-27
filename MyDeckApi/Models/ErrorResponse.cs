namespace MyDeckApi.Models;

/// <summary>
/// Standard error response DTO
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Error message describing what went wrong
    /// </summary>
    public string Error { get; set; } = string.Empty;
}
