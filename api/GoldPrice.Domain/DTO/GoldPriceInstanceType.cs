using System.Text.Json.Serialization;

namespace GoldPrice.Api.Models;
public enum GoldPriceInstanceType
{
    [JsonStringEnumMemberName("Buy")]
    Buy,
    [JsonStringEnumMemberName("Sell")]
    Sell,
}