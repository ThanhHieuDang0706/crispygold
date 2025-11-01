using System.Globalization;
using GoldPrice.Domain.DTO;
using Microsoft.Playwright;

namespace GoldPrice.Api.Scrapers
{
    public class SjcGoldPriceScraperWorker : BaseGoldPriceScraperTimerWorker
    {
        private readonly ILogger<SjcGoldPriceScraperWorker> _logger;
        private const string GoldPricePageUrl = "https://sjc.com.vn/bieu-do-gia-vang";
        private const string Source = "SJC_VN";

        public SjcGoldPriceScraperWorker(ILogger<SjcGoldPriceScraperWorker> logger) : base(logger)
        {
            _logger = logger;
        }

        public override async Task<(GoldPriceInstance BuyPriceInstance, GoldPriceInstance SellPriceInstance)>
            ScrapeCurrentGoldPriceAsync()
        {
            var buyPriceInstance =
                new GoldPriceInstance(0, DateTimeOffset.Now, Source, GoldPriceInstanceType.Buy, Currency.VND);
            var sellPriceInstance =
                new GoldPriceInstance(0, buyPriceInstance.RetrievedAt, Source, GoldPriceInstanceType.Sell,
                    Currency.VND);
            _logger.LogInformation("Start scraping {source} at {url} at {time}", Source, GoldPricePageUrl,
                buyPriceInstance.RetrievedAt);

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync();
            var page = await browser.NewPageAsync();
            await page.GotoAsync(GoldPricePageUrl);

            // buy price
            await page.WaitForSelectorAsync("#ctl00_divCenter");
            var buyPriceElement = await page.QuerySelectorAsync("tr > td:nth-child(3) > span:nth-child(1)");
            if (buyPriceElement != null)
            {
                var textPrice = await buyPriceElement.InnerTextAsync();
                buyPriceInstance.Price = decimal.Parse(textPrice, System.Globalization.NumberStyles.AllowThousands,
                    CultureInfo.InvariantCulture
                );
                _logger.LogInformation("Buy time at {time} is {price} from {source}", buyPriceInstance.RetrievedAt,
                    buyPriceInstance.Price, Source);
            }

            // sell price 
            var sellPriceElement =
                await page.QuerySelectorAsync("table > tbody > tr:nth-child(1) > td:nth-child(4) > span:nth-child(1)");
            if (sellPriceElement != null)
            {
                sellPriceInstance.Price = decimal.Parse(await sellPriceElement.InnerTextAsync(),
                    NumberStyles.AllowThousands, CultureInfo.InvariantCulture
                );
                _logger.LogInformation("Buy time at {time} is {price} from {source}", sellPriceInstance.RetrievedAt,
                    sellPriceInstance.Price, Source);
            }

            return (buyPriceInstance, sellPriceInstance);
        }
    }
}