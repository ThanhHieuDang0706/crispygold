namespace GoldPrice.Domain.DTO;


public record GoldPriceInstance(
    decimal Price,
    DateTimeOffset RetrievedAt,
    string Source,
    GoldPriceInstanceType Type,
    Currency Currency
)
{
    public decimal Price { get; set; }
};