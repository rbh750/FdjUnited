using Newtonsoft.Json;

namespace Common.Entities;

// Native ExchangeRate API response
// taken from https://v6.exchangerate-api.com/v6/0b69f753ad3e57bef226ed02/latest/USD
public record ExchangeRateApiResponse
{
    [JsonProperty("result")] public string Result { get; init; } = string.Empty;
    [JsonProperty("documentation")] public string Documentation { get; init; } = string.Empty;
    [JsonProperty("terms_of_use")] public string TermsOfUse { get; init; } = string.Empty;
    [JsonProperty("time_last_update_unix")] public long TimeLastUpdateUnix { get; init; }
    [JsonProperty("time_last_update_utc")] public string TimeLastUpdateUtc { get; init; } = string.Empty;
    [JsonProperty("time_next_update_unix")] public long TimeNextUpdateUnix { get; init; }
    [JsonProperty("time_next_update_utc")] public string TimeNextUpdateUtc { get; init; } = string.Empty;
    [JsonProperty("base_code")] public string BaseCode { get; init; } = string.Empty;
    [JsonProperty("conversion_rates")] public Dictionary<string, decimal> ConversionRates { get; init; } = new();
}