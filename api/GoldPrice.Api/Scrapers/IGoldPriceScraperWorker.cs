
using GoldPrice.Domain.DTO;

namespace GoldPrice.Api.Scrapers
{
    public interface IGoldPriceScraperWorker : IDisposable
    {
        Task<(GoldPriceInstance BuyPriceInstance, GoldPriceInstance SellPriceInstance)> ScrapeCurrentGoldPriceAsync();
    }
}