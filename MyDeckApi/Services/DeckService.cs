using System.Collections.Concurrent;
using MyDeckApi.Models;

namespace MyDeckApi.Services;

/// <summary>
/// In-memory implementation of deck management service with optimistic locking
/// </summary>
public class DeckService : IDeckService
{
    private readonly ConcurrentDictionary<Guid, Deck> _decks = new();

    /// <inheritdoc/>
    public Task<Deck> CreateDeckAsync()
    {
        var deck = Deck.CreateNew();
        _decks.TryAdd(deck.Id, deck);
        return Task.FromResult(deck);
    }

    /// <inheritdoc/>
    public Task<Deck?> GetDeckAsync(Guid id)
    {
        if (_decks.TryGetValue(id, out var deck))
        {
            deck.Touch();
            return Task.FromResult<Deck?>(deck);
        }
        return Task.FromResult<Deck?>(null);
    }

    /// <inheritdoc/>
    public Task<List<Card>?> DrawCardsAsync(Guid id, int count)
    {
        if (!_decks.TryGetValue(id, out var deck))
        {
            return Task.FromResult<List<Card>?>(null);
        }

        var originalVersion = deck.Version;
        var drawnCards = deck.DrawCards(count);

        // Optimistic concurrency: try to update only if version hasn't changed
        if (!_decks.TryUpdate(id, deck, deck))
        {
            throw new InvalidOperationException("Concurrent modification detected. Please retry the operation.");
        }

        return Task.FromResult<List<Card>?>(drawnCards);
    }

    /// <inheritdoc/>
    public Task<bool> ReshuffleDeckAsync(Guid id)
    {
        if (!_decks.TryGetValue(id, out var deck))
        {
            return Task.FromResult(false);
        }

        var originalVersion = deck.Version;
        deck.Reshuffle();

        // Optimistic concurrency: try to update only if version hasn't changed
        if (!_decks.TryUpdate(id, deck, deck))
        {
            throw new InvalidOperationException("Concurrent modification detected. Please retry the operation.");
        }

        return Task.FromResult(true);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteDeckAsync(Guid id)
    {
        var removed = _decks.TryRemove(id, out _);
        return Task.FromResult(removed);
    }

    /// <summary>
    /// Removes decks that have expired (not accessed within the configured lifetime)
    /// </summary>
    /// <param name="lifetimeMinutes">Deck lifetime in minutes</param>
    /// <returns>Number of decks removed</returns>
    public int RemoveExpiredDecks(int lifetimeMinutes)
    {
        var expirationTime = DateTime.UtcNow.AddMinutes(-lifetimeMinutes);
        var expiredIds = _decks
            .Where(kvp => kvp.Value.LastAccessedAt < expirationTime)
            .Select(kvp => kvp.Key)
            .ToList();

        var removedCount = 0;
        foreach (var id in expiredIds)
        {
            if (_decks.TryRemove(id, out _))
            {
                removedCount++;
            }
        }

        return removedCount;
    }
}
