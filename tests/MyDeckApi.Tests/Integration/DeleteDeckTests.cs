using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MyDeckApi.Models;
using FluentAssertions;
using Xunit;

namespace MyDeckApi.Tests.Integration;

public class DeleteDeckTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public DeleteDeckTests(WebApplicationFactory<Program> factory)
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
    public async Task DeleteDeck_WithValidId_ShouldReturn204()
    {
        // Arrange
        var deckId = await CreateDeckAsync();

        // Act
        var response = await _client.DeleteAsync($"/api/decks/{deckId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteDeck_ShouldRemoveDeck()
    {
        // Arrange
        var deckId = await CreateDeckAsync();

        // Act
        await _client.DeleteAsync($"/api/decks/{deckId}");
        var getResponse = await _client.GetAsync($"/api/decks/{deckId}");

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteDeck_WithNonExistentId_ShouldReturn204()
    {
        // Act
        var response = await _client.DeleteAsync($"/api/decks/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent, "DELETE is idempotent");
    }

    [Fact]
    public async Task DeleteDeck_Twice_ShouldReturn204BothTimes()
    {
        // Arrange
        var deckId = await CreateDeckAsync();

        // Act
        var response1 = await _client.DeleteAsync($"/api/decks/{deckId}");
        var response2 = await _client.DeleteAsync($"/api/decks/{deckId}");

        // Assert
        response1.StatusCode.Should().Be(HttpStatusCode.NoContent);
        response2.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
}
