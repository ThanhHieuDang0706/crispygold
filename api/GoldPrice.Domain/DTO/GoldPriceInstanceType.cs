using System.Text.Json.Serialization;

namespace GoldPrice.Domain.DTO;
public enum GoldPriceInstanceType
{
    [JsonStringEnumMemberName("Buy")]
    Buy,
    [JsonStringEnumMemberName("Sell")]
    Sell,
}