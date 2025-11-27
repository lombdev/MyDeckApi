using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MyDeckApi.Models;
using FluentAssertions;
using Xunit;

namespace MyDeckApi.Tests.Integration;

public class ReshuffleDeckTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ReshuffleDeckTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<Guid> CreateDeckAsync()
    {
        var response = await _client.PostAsync("/api/decks", null);
        var result = await response.Content.ReadFromJsonAsync<CreateDeckResponse>();
        return result!.DeckId;
    }

    [Fact]
    public async Task Reshuffle_WithValidId_ShouldReturn200()
    {
        // Arrange
        var deckId = await CreateDeckAsync();

        // Act
        var response = await _client.PutAsync($"/api/decks/{deckId}/reshuffle", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Reshuffle_ShouldRestoreAllCards()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var drawRequest = new DrawRequest { Count = 30 };
        await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", drawRequest);

        // Act
        await _client.PutAsync($"/api/decks/{deckId}/reshuffle", null);
        var deckResponse = await _client.GetAsync($"/api/decks/{deckId}");
        var deck = await deckResponse.Content.ReadFromJsonAsync<DeckResponse>();

        // Assert
        deck!.Remaining.Should().Be(52, "reshuffle restores all 52 cards");
        deck.Cards.Should().HaveCount(52);
    }

    [Fact]
    public async Task Reshuffle_WithNonExistentId_ShouldReturn404()
    {
        // Act
        var response = await _client.PutAsync($"/api/decks/{Guid.NewGuid()}/reshuffle", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Reshuffle_ShouldShuffleCardOrder()
    {
        // Arrange
        var deckId = await CreateDeckAsync();

        // Get initial card order
        var initialResponse = await _client.GetAsync($"/api/decks/{deckId}");
        var initialDeck = await initialResponse.Content.ReadFromJsonAsync<DeckResponse>();
        var initialOrder = initialDeck!.Cards.Select(c => $"{c.Rank} of {c.Suit}").ToList();

        // Act
        await _client.PutAsync($"/api/decks/{deckId}/reshuffle", null);
        var reshuffledResponse = await _client.GetAsync($"/api/decks/{deckId}");
        var reshuffledDeck = await reshuffledResponse.Content.ReadFromJsonAsync<DeckResponse>();
        var reshuffledOrder = reshuffledDeck!.Cards.Select(c => $"{c.Rank} of {c.Suit}").ToList();

        // Assert
        reshuffledOrder.Should().NotEqual(initialOrder, "reshuffle should change card order");
    }

    [Fact]
    public async Task Reshuffle_AfterDrawingAllCards_ShouldRestoreFullDeck()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var drawRequest = new DrawRequest { Count = 52 };
        await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", drawRequest);

        // Verify deck is empty
        var emptyDeckResponse = await _client.GetAsync($"/api/decks/{deckId}");
        var emptyDeck = await emptyDeckResponse.Content.ReadFromJsonAsync<DeckResponse>();
        emptyDeck!.Remaining.Should().Be(0);

        // Act
        await _client.PutAsync($"/api/decks/{deckId}/reshuffle", null);
        var reshuffledResponse = await _client.GetAsync($"/api/decks/{deckId}");
        var reshuffledDeck = await reshuffledResponse.Content.ReadFromJsonAsync<DeckResponse>();

        // Assert
        reshuffledDeck!.Remaining.Should().Be(52);
        reshuffledDeck.Cards.Should().HaveCount(52);
    }
}
