using Newtonsoft.Json;

namespace Common.Entities;

public record CurrencyConverterResponse
{
    [JsonProperty(PropertyName = "amount")]  public decimal Amount { get; init; }
    [JsonProperty(PropertyName = "inputCurrency")]  public string InputCurrency { get; init; } = string.Empty;
    [JsonProperty(PropertyName = "outputCurrency")]  public string OutputCurrency { get; init; } = string.Empty;
    [JsonProperty(PropertyName = "value")]  public decimal Value { get; init; }
}
