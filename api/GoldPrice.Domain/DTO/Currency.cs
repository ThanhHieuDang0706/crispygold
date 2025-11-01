using System.Text.Json.Serialization;

namespace GoldPrice.Domain.DTO;

public enum Currency
{
    [JsonStringEnumMemberName("VND")]
    VND
}