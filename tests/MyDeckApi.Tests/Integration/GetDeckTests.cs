using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MyDeckApi.Models;
using FluentAssertions;
using Xunit;

namespace MyDeckApi.Tests.Integration;

public class GetDeckTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public GetDeckTests(WebApplicationFactory<Program> factory)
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
    public async Task GetDeck_WithValidId_ShouldReturn200()
    {
        // Arrange
        var deckId = await CreateDeckAsync();

        // Act
        var response = await _client.GetAsync($"/api/decks/{deckId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetDeck_ShouldReturnDeckInformation()
    {
        // Arrange
        var deckId = await CreateDeckAsync();

        // Act
        var response = await _client.GetAsync($"/api/decks/{deckId}");
        var result = await response.Content.ReadFromJsonAsync<DeckResponse>();

        // Assert
        result.Should().NotBeNull();
        result!.DeckId.Should().Be(deckId);
        result.Remaining.Should().Be(52);
        result.Cards.Should().HaveCount(52);
    }

    [Fact]
    public async Task GetDeck_WithNonExistentId_ShouldReturn404()
    {
        // Act
        var response = await _client.GetAsync($"/api/decks/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetDeck_AfterDrawing_ShouldShowReducedCards()
    {
        // Arrange
        var deckId = await CreateDeckAsync();
        var drawRequest = new DrawRequest { Count = 10 };
        await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", drawRequest);

        // Act
        var response = await _client.GetAsync($"/api/decks/{deckId}");
        var result = await response.Content.ReadFromJsonAsync<DeckResponse>();

        // Assert
        result!.Remaining.Should().Be(42);
        result.Cards.Should().HaveCount(42);
    }
}
