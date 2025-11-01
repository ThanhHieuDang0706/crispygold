using GoldPrice.Domain.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GoldPrice.DataAccess;

public static class DataAccessServiceCollectionExtension
{
    public static IServiceCollection AddDataAccessServices(this IServiceCollection services, string connectionString)
    {
        services.AddDbContextPool<GoldPriceDatabaseContext>(opt =>
        {
            opt.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            opt.UseNpgsql(connectionString, pgOptions =>
            {
                pgOptions.MapEnum<Currency>("currency");
            });
        });
    }
}