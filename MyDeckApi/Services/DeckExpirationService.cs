using Microsoft.Extensions.Options;

namespace MyDeckApi.Services;

/// <summary>
/// Configuration settings for deck expiration
/// </summary>
public class DeckSettings
{
    /// <summary>
    /// Interval in minutes between expiration checks
    /// </summary>
    public int ExpirationCheckIntervalMinutes { get; set; } = 5;

    /// <summary>
    /// Deck lifetime in minutes before automatic removal
    /// </summary>
    public int DeckLifetimeMinutes { get; set; } = 60;
}

/// <summary>
/// Background service that periodically removes expired decks
/// </summary>
public class DeckExpirationService : BackgroundService
{
    private readonly DeckService _deckService;
    private readonly DeckSettings _settings;
    private readonly ILogger<DeckExpirationService> _logger;

    public DeckExpirationService(
        IDeckService deckService,
        IOptions<DeckSettings> settings,
        ILogger<DeckExpirationService> logger)
    {
        _deckService = (DeckService)deckService;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Deck expiration service started. Check interval: {Interval} minutes, Deck lifetime: {Lifetime} minutes",
            _settings.ExpirationCheckIntervalMinutes,
            _settings.DeckLifetimeMinutes);

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(_settings.ExpirationCheckIntervalMinutes));

        while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                var removedCount = _deckService.RemoveExpiredDecks(_settings.DeckLifetimeMinutes);
                if (removedCount > 0)
                {
                    _logger.LogInformation("Removed {Count} expired decks", removedCount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while removing expired decks");
            }
        }

        _logger.LogInformation("Deck expiration service stopped");
    }
}
