using System.ComponentModel.DataAnnotations;
using GoldPrice.Domain.DTO;

namespace GoldPrice.Domain.Entities;

public class GoldPrice
{
    [Key]
    public int Id { get; set; }
    public DateTimeOffset RetrievedAt { get; set; }
    public decimal Price { get; set; }
    public Currency Currency { get; set; }
    public GoldPriceInstanceType Type { get; set; }
}