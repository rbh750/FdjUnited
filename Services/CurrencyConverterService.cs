using Common.Entities;
using Common.Enums;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Services;

public interface ICurrencyConverterService
{
    Task<CurrencyConverterResponse?> Convert(int amount, Currencies inputCurrency, Currencies outputCurrency);
}

// Convert AUD to USD currency by calling an external API with retry policy.
public class CurrencyConverterService(
    IOptions<ApiSettings> apiSettings,
    HttpClient httpClient,
    IHttpRetryPolicyService retryPolicyService) : ICurrencyConverterService
{
    public async Task<CurrencyConverterResponse?> Convert(int amount, Currencies inputCurrency, Currencies outputCurrency)
    {
        // Assuming that only AUD to USD conversion is allowed.
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.");
        if (inputCurrency != Currencies.AUD) throw new ArgumentException("Input currency must be AUD.");
        if (outputCurrency != Currencies.USD) throw new ArgumentException("Output currency must be USD.");

        var inputCurrencyCode = inputCurrency.ToString();
        var outputCurrencyCode = outputCurrency.ToString();
        var apiUrl = $"{apiSettings.Value.BaseUrl}{apiSettings.Value.Key}/latest/{inputCurrencyCode}";

        // Make GET request with retry policy.
        var response = await retryPolicyService.ExecuteWithRetryAsync(async () =>
        {
            return await httpClient.GetAsync(apiUrl);
        });

        // Unsuccessful response.
        if (!response.IsSuccessStatusCode) return null;

        // Parse the API response and deserialize it into the native response model.
        var responseJson = await response.Content.ReadAsStringAsync();
        var exchangeRateApiResponse = JsonConvert.DeserializeObject<ExchangeRateApiResponse>(responseJson);

        // Check if the API call returned any content.
        if (exchangeRateApiResponse == null || exchangeRateApiResponse.Result != "success") return null;

        // Extract the conversion rate for the target currency (USD).
        if (!exchangeRateApiResponse.ConversionRates.TryGetValue(outputCurrencyCode, out var conversionRate)) return null;

        // Return the standardized response mentioned in the PDF document.
        return new CurrencyConverterResponse
        {
            Amount = amount,
            InputCurrency = inputCurrencyCode,
            OutputCurrency = outputCurrencyCode,
            Value = amount * conversionRate
        };
    }
}
