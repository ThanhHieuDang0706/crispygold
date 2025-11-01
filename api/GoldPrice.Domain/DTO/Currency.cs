using System.Text.Json.Serialization;

namespace GoldPrice.DataAccess.Models;

public enum Currency
{
    [JsonStringEnumMemberName("VND")]
    VND
}