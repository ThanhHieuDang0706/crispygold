using Microsoft.EntityFrameworkCore;

namespace GoldPrice.DataAccess;

public class GoldPriceDatabaseContext : DbContext
{
    public DbSet<Domain.Entities.GoldPrice> GoldPrices { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("<connection string>");
}