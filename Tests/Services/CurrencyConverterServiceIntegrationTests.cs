using Common.Enums;
using Services;

namespace Tests.Services;

public class CurrencyConverterServiceIntegrationTests(ICurrencyConverterService currencyConverterService)
{
    [Fact]
    public async Task Convert_WithValidRequest_ReturnsSuccessfulConversion()
    {
        // Act
        var result = await currencyConverterService.Convert(100, Currencies.AUD, Currencies.USD);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(100, result.Amount);
        Assert.Equal("AUD", result.InputCurrency);
        Assert.Equal("USD", result.OutputCurrency);
        Assert.True(result.Value > 0, "Conversion value should be greater than zero");
        
        // Verify the conversion makes sense (AUD to USD is typically between 0.6 and 0.8)
        var conversionRate = result.Value / result.Amount;
        Assert.True(conversionRate > 0.5m && conversionRate < 1.2m, 
            $"Conversion rate {conversionRate} seems unrealistic for AUD to USD");
    }

    [Fact]
    public async Task Convert_WithInvalidAmount_ThrowsArgumentException()
    {
        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            currencyConverterService.Convert(0, Currencies.AUD, Currencies.USD));
        
        Assert.Equal("Amount must be greater than zero.", exception.Message);
    }
}