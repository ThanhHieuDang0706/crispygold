namespace GoldPrice.Api.Scrapers;

public static class AddScrapersServiceCollectionExtensions
{
    public static IServiceCollection AddGoldPriceScrapers(this IServiceCollection services)
    {
        services.AddHostedService<SjcGoldPriceScraperWorker>();
        return services;
    }
}