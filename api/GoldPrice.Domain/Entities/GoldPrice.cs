using GoldPrice.Api.Models;
using GoldPrice.DataAccess.Models;

namespace GoldPrice.DataAccess.Entities;

public class GoldPrice
{
    public int Id { get; set; }
    public DateTimeOffset RetrievedAt { get; set; }
    public decimal Price { get; set; }
    public Currency
}