
using GoldPrice.Domain.DTO;

namespace GoldPrice.Api.Scrapers;

public abstract class BaseGoldPriceScraperTimerWorker : BackgroundService, IGoldPriceScraperWorker
{
    private readonly ILogger<BaseGoldPriceScraperTimerWorker> _logger;
    public abstract Task<(GoldPriceInstance BuyPriceInstance, GoldPriceInstance SellPriceInstance)> ScrapeCurrentGoldPriceAsync();

    protected BaseGoldPriceScraperTimerWorker(ILogger<BaseGoldPriceScraperTimerWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var timer = new PeriodicTimer(TimeSpan.FromMinutes(GoldPriceConstants.ScraperWorkerIntervalInMinutes));
        while (!stoppingToken.IsCancellationRequested)
        {
            await ScrapeCurrentGoldPriceAsync();
            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    // get result and insert to some persistence
                    await ScrapeCurrentGoldPriceAsync();
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Scraping timer worker cancelled");
            }
        }
    }
}