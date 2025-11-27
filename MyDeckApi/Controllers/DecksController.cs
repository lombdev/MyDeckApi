using Microsoft.AspNetCore.Mvc;
using MyDeckApi.Models;
using MyDeckApi.Services;

namespace MyDeckApi.Controllers;

/// <summary>
/// Controller for managing deck operations
/// </summary>
[ApiController]
[Route("api/decks")]
public class DecksController : ControllerBase
{
    private readonly IDeckService _deckService;
    private readonly ILogger<DecksController> _logger;

    public DecksController(IDeckService deckService, ILogger<DecksController> logger)
    {
        _deckService = deckService;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new shuffled deck with 52 cards
    /// </summary>
    /// <returns>The created deck with its ID and remaining card count</returns>
    /// <response code="201">Deck created successfully</response>
    [HttpPost]
    [ProducesResponseType(typeof(CreateDeckResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<CreateDeckResponse>> CreateDeck()
    {
        try
        {
            var deck = await _deckService.CreateDeckAsync();

            var response = new CreateDeckResponse
            {
                DeckId = deck.Id,
                Remaining = deck.RemainingCards.Count
            };

            _logger.LogInformation("Created deck {DeckId} with {Remaining} cards", deck.Id, deck.RemainingCards.Count);

            return CreatedAtAction(nameof(GetDeck), new { id = deck.Id }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating deck");
            return StatusCode(500, new ErrorResponse { Error = "An error occurred while creating the deck" });
        }
    }

    /// <summary>
    /// Retrieves information about a specific deck
    /// </summary>
    /// <param name="id">The deck identifier</param>
    /// <returns>The deck information including remaining cards</returns>
    /// <response code="200">Deck found</response>
    /// <response code="404">Deck not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DeckResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeckResponse>> GetDeck(Guid id)
    {
        var deck = await _deckService.GetDeckAsync(id);

        if (deck == null)
        {
            return NotFound(new ErrorResponse { Error = "Deck not found" });
        }

        var response = new DeckResponse
        {
            DeckId = deck.Id,
            Remaining = deck.RemainingCards.Count,
            Cards = deck.RemainingCards.Select(CardDto.FromCard).ToList()
        };

        return Ok(response);
    }

    /// <summary>
    /// Draws cards from a deck
    /// </summary>
    /// <param name="id">The deck identifier</param>
    /// <param name="request">The draw request specifying number of cards</param>
    /// <returns>The drawn cards</returns>
    /// <response code="200">Cards drawn successfully</response>
    /// <response code="400">Invalid request (e.g., requesting more cards than available)</response>
    /// <response code="404">Deck not found</response>
    /// <response code="409">Concurrent modification detected</response>
    [HttpPost("{id}/draw")]
    [ProducesResponseType(typeof(DrawResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DrawResponse>> DrawCards(Guid id, [FromBody] DrawRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ErrorResponse { Error = "Invalid request" });
        }

        try
        {
            var drawnCards = await _deckService.DrawCardsAsync(id, request.Count);

            if (drawnCards == null)
            {
                return NotFound(new ErrorResponse { Error = "Deck not found" });
            }

            var response = new DrawResponse
            {
                Cards = drawnCards.Select(CardDto.FromCard).ToList()
            };

            _logger.LogInformation("Drew {Count} cards from deck {DeckId}", request.Count, id);

            return Ok(response);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("Concurrent modification"))
        {
            return Conflict(new ErrorResponse { Error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ErrorResponse { Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error drawing cards from deck {DeckId}", id);
            return StatusCode(500, new ErrorResponse { Error = "An error occurred while drawing cards" });
        }
    }

    /// <summary>
    /// Reshuffles all 52 cards back into the deck
    /// </summary>
    /// <param name="id">The deck identifier</param>
    /// <returns>No content on success</returns>
    /// <response code="200">Deck reshuffled successfully</response>
    /// <response code="404">Deck not found</response>
    /// <response code="409">Concurrent modification detected</response>
    [HttpPut("{id}/reshuffle")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Reshuffle(Guid id)
    {
        try
        {
            var success = await _deckService.ReshuffleDeckAsync(id);

            if (!success)
            {
                return NotFound(new ErrorResponse { Error = "Deck not found" });
            }

            _logger.LogInformation("Reshuffled deck {DeckId}", id);

            return Ok();
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("Concurrent modification"))
        {
            return Conflict(new ErrorResponse { Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reshuffling deck {DeckId}", id);
            return StatusCode(500, new ErrorResponse { Error = "An error occurred while reshuffling the deck" });
        }
    }

    /// <summary>
    /// Deletes a deck
    /// </summary>
    /// <param name="id">The deck identifier</param>
    /// <returns>No content on success</returns>
    /// <response code="204">Deck deleted successfully</response>
    /// <response code="404">Deck not found (still returns 204 for idempotency)</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteDeck(Guid id)
    {
        try
        {
            await _deckService.DeleteDeckAsync(id);

            _logger.LogInformation("Deleted deck {DeckId}", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting deck {DeckId}", id);
            return StatusCode(500, new ErrorResponse { Error = "An error occurred while deleting the deck" });
        }
    }
}
