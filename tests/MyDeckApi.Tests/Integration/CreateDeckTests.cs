using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MyDeckApi.Models;
using FluentAssertions;
using Xunit;

namespace MyDeckApi.Tests.Integration;

public class CreateDeckTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CreateDeckTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateDeck_ShouldReturn201Created()
    {
        // Act
        var response = await _client.PostAsync("/api/decks", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task CreateDeck_ShouldReturnDeckId()
    {
        // Act
        var response = await _client.PostAsync("/api/decks", null);
        var result = await response.Content.ReadFromJsonAsync<CreateDeckResponse>();

        // Assert
        result.Should().NotBeNull();
        result!.DeckId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateDeck_ShouldReturn52RemainingCards()
    {
        // Act
        var response = await _client.PostAsync("/api/decks", null);
        var result = await response.Content.ReadFromJsonAsync<CreateDeckResponse>();

        // Assert
        result.Should().NotBeNull();
        result!.Remaining.Should().Be(52);
    }

    [Fact]
    public async Task CreateDeck_ShouldReturnLocationHeader()
    {
        // Act
        var response = await _client.PostAsync("/api/decks", null);

        // Assert
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/api/decks/");
    }

    [Fact]
    public async Task CreateDeck_ShouldCreateUniqueDeck()
    {
        // Act
        var response1 = await _client.PostAsync("/api/decks", null);
        var deck1 = await response1.Content.ReadFromJsonAsync<CreateDeckResponse>();

        var response2 = await _client.PostAsync("/api/decks", null);
        var deck2 = await response2.Content.ReadFromJsonAsync<CreateDeckResponse>();

        // Assert
        deck1!.DeckId.Should().NotBe(deck2!.DeckId);
    }

    [Fact]
    public async Task CreateDeck_ShouldBeRetrievableImmediately()
    {
        // Arrange
        var createResponse = await _client.PostAsync("/api/decks", null);
        var createResult = await createResponse.Content.ReadFromJsonAsync<CreateDeckResponse>();

        // Act
        var getResponse = await _client.GetAsync($"/api/decks/{createResult!.DeckId}");

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var deck = await getResponse.Content.ReadFromJsonAsync<DeckResponse>();
        deck.Should().NotBeNull();
        deck!.DeckId.Should().Be(createResult.DeckId);
        deck.Remaining.Should().Be(52);
    }
}
