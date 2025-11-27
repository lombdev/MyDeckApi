using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MyDeckApi.Models;
using FluentAssertions;
using Xunit;

namespace MyDeckApi.Tests.Integration;

public class EndToEndTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public EndToEndTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CompleteWorkflow_CreateDrawReshuffleDelete_ShouldWork()
    {
        // Step 1: Create a deck
        var createResponse = await _client.PostAsync("/api/decks", null);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createResult = await createResponse.Content.ReadFromJsonAsync<CreateDeckResponse>();
        createResult.Should().NotBeNull();
        createResult!.Remaining.Should().Be(52);
        var deckId = createResult.DeckId;

        // Step 2: Query the deck
        var getResponse = await _client.GetAsync($"/api/decks/{deckId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var deck = await getResponse.Content.ReadFromJsonAsync<DeckResponse>();
        deck!.Remaining.Should().Be(52);
        deck.Cards.Should().HaveCount(52);

        // Step 3: Draw some cards
        var drawRequest = new DrawRequest { Count = 10 };
        var drawResponse = await _client.PostAsJsonAsync($"/api/decks/{deckId}/draw", drawRequest);
        drawResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var drawResult = await drawResponse.Content.ReadFromJsonAsync<DrawResponse>();
        drawResult!.Cards.Should().HaveCount(10);

        // Step 4: Verify deck has fewer cards
        var afterDrawResponse = await _client.GetAsync($"/api/decks/{deckId}");
        var afterDrawDeck = await afterDrawResponse.Content.ReadFromJsonAsync<DeckResponse>();
        afterDrawDeck!.Remaining.Should().Be(42);

        // Step 5: Reshuffle the deck
        var reshuffleResponse = await _client.PutAsync($"/api/decks/{deckId}/reshuffle", null);
        reshuffleResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Step 6: Verify all cards are back
        var afterReshuffleResponse = await _client.GetAsync($"/api/decks/{deckId}");
        var afterReshuffleDeck = await afterReshuffleResponse.Content.ReadFromJsonAsync<DeckResponse>();
        afterReshuffleDeck!.Remaining.Should().Be(52);

        // Step 7: Delete the deck
        var deleteResponse = await _client.DeleteAsync($"/api/decks/{deckId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Step 8: Verify deck is gone
        var finalGetResponse = await _client.GetAsync($"/api/decks/{deckId}");
        finalGetResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task MultipleDecks_ShouldBeIndependent()
    {
        // Create two decks
        var createResponse1 = await _client.PostAsync("/api/decks", null);
        var deck1 = await createResponse1.Content.ReadFromJsonAsync<CreateDeckResponse>();

        var createResponse2 = await _client.PostAsync("/api/decks", null);
        var deck2 = await createResponse2.Content.ReadFromJsonAsync<CreateDeckResponse>();

        // Draw from first deck
        var drawRequest = new DrawRequest { Count = 20 };
        await _client.PostAsJsonAsync($"/api/decks/{deck1!.DeckId}/draw", drawRequest);

        // Verify first deck has 32 cards
        var getDeck1 = await _client.GetAsync($"/api/decks/{deck1.DeckId}");
        var deck1State = await getDeck1.Content.ReadFromJsonAsync<DeckResponse>();
        deck1State!.Remaining.Should().Be(32);

        // Verify second deck still has 52 cards
        var getDeck2 = await _client.GetAsync($"/api/decks/{deck2!.DeckId}");
        var deck2State = await getDeck2.Content.ReadFromJsonAsync<DeckResponse>();
        deck2State!.Remaining.Should().Be(52);
    }
}
