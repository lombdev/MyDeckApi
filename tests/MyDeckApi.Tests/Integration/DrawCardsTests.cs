using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MyDeckApi.Models;
using FluentAssertions;
using Xunit;

namespace MyDeckApi.Tests.Integration;

public class DrawCardsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DrawCardsTests(WebApplicationFactory<Program> factory)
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
    public async Task DrawCards_WithValidCount_ShouldReturn200()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var request = new DrawRequest { Count = 5 };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DrawCards_ShouldReturnDrawnCards()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var request = new DrawRequest { Count = 5 };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", request);
        var result = await response.Content.ReadFromJsonAsync<DrawResponse>();

        // Assert
        result.Should().NotBeNull();
        result!.Cards.Should().HaveCount(5);
        result.Cards.Should().AllSatisfy(card =>
        {
            card.Suit.Should().NotBeNullOrEmpty();
            card.Rank.Should().NotBeNullOrEmpty();
        });
    }

    [Fact]
    public async Task DrawCards_ShouldReduceDeckSize()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var request = new DrawRequest { Count = 10 };

        // Act
        await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", request);
        var deckResponse = await _client.GetAsync($"/api/decks/{deckId}");
        var deck = await deckResponse.Content.ReadFromJsonAsync<DeckResponse>();

        // Assert
        deck!.Remaining.Should().Be(42, "52 - 10 = 42 cards remaining");
    }

    [Fact]
    public async Task DrawCards_WithZeroCount_ShouldReturnEmptyArray()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var request = new DrawRequest { Count = 0 };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", request);
        var result = await response.Content.ReadFromJsonAsync<DrawResponse>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result!.Cards.Should().BeEmpty();
    }

    [Fact]
    public async Task DrawCards_MoreThanAvailable_ShouldReturn400()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var request = new DrawRequest { Count = 53 };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DrawCards_FromNonExistentDeck_ShouldReturn404()
    {
        // Arrange
        var request = new DrawRequest { Count = 5 };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/decks/{Guid.NewGuid()}/draw", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DrawCards_WithNegativeCount_ShouldReturn400()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var request = new DrawRequest { Count = -1 };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DrawCards_MultipleTimes_ShouldNotReturnSameCards()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var request = new DrawRequest { Count = 5 };

        // Act
        var response1 = await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", request);
        var draw1 = await response1.Content.ReadFromJsonAsync<DrawResponse>();

        var response2 = await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", request);
        var draw2 = await response2.Content.ReadFromJsonAsync<DrawResponse>();

        // Assert
        var cards1 = draw1!.Cards.Select(c => $"{c.Rank} of {c.Suit}").ToList();
        var cards2 = draw2!.Cards.Select(c => $"{c.Rank} of {c.Suit}").ToList();
        cards1.Should().NotIntersectWith(cards2, "each card can only be drawn once");
    }

    [Fact]
    public async Task DrawCards_AllCards_ShouldLeaveEmptyDeck()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var request = new DrawRequest { Count = 52 };

        // Act
        await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", request);
        var deckResponse = await _client.GetAsync($"/api/decks/{deckId}");
        var deck = await deckResponse.Content.ReadFromJsonAsync<DeckResponse>();

        // Assert
        deck!.Remaining.Should().Be(0);
        deck.Cards.Should().BeEmpty();
    }
}
