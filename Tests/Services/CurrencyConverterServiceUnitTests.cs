using Common.Entities;
using Common.Enums;
using Microsoft.Extensions.Options;
using Moq;
using Newtonsoft.Json;
using Services;
using System.Net;
using System.Text;

namespace Tests.Services;

public class CurrencyConverterServiceUnitTests
{
    private readonly Mock<IOptions<ApiSettings>> mockApiSettings = new();
    private readonly Mock<IHttpRetryPolicyService> mockRetryPolicyService = new();
    private readonly Mock<HttpMessageHandler> mockHttpMessageHandler = new();
    private readonly HttpClient httpClient = default!;
    private readonly CurrencyConverterService service = default!;

    public CurrencyConverterServiceUnitTests()
    {
        // Create HttpClient with mocked handler
        httpClient = new HttpClient(mockHttpMessageHandler.Object);

        // Setup ApiSettings
        var apiSettings = new ApiSettings
        {
            BaseUrl = "https://api.test.com/",
            Key = "dummy",
            RetryCount = 3,
            RetryDelaySeconds = 1,
            TimeoutSeconds = 30
        };

        mockApiSettings.Setup(x => x.Value).Returns(apiSettings);
        service = new CurrencyConverterService(mockApiSettings.Object, httpClient, mockRetryPolicyService.Object);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Convert_WhenAmountThatIsZeroOrNegative_ThrowsArgumentException(int amount)
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.Convert(amount, Currencies.AUD, Currencies.USD));
        Assert.Equal("Amount must be greater than zero.", exception.Message);
    }


    [Theory]
    [InlineData(100, 0.75, 75.0)]
    [InlineData(50, 0.8, 40.0)]
    public async Task Convert_WhenAmmountIsValid_ReturnsCorrectResponse(int amount, decimal conversionRate, decimal expectedValue)
    {
        // Arrange
        var apiResponse = new ExchangeRateApiResponse
        {
            Result = "success",
            ConversionRates = new Dictionary<string, decimal> { { "USD", conversionRate } }
        };

        var jsonResponse = JsonConvert.SerializeObject(apiResponse);
        var successResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
        };

        mockRetryPolicyService
            .Setup(x => x.ExecuteWithRetryAsync(It.IsAny<Func<Task<HttpResponseMessage>>>()))
            .ReturnsAsync(successResponse);

        // Act
        var result = await service.Convert(amount, Currencies.AUD, Currencies.USD);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(amount, result.Amount);
        Assert.Equal("AUD", result.InputCurrency);
        Assert.Equal("USD", result.OutputCurrency);
        Assert.Equal(expectedValue, result.Value);
    }


    [Fact]
    public async Task Convert_CallsRetryPolicyWithHttpRequestDelegate()
    {
        // Arrange
        var apiResponse = new ExchangeRateApiResponse
        {
            Result = "success",
            ConversionRates = new Dictionary<string, decimal> { { "USD", 0.75m } }
        };

        var jsonResponse = JsonConvert.SerializeObject(apiResponse);
        var successResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
        };

        // Mock the API call function.
        Func<Task<HttpResponseMessage>>? capturedFunc = null;

        // Configure the retry policy to capture this function.
        mockRetryPolicyService
            .Setup(x => x.ExecuteWithRetryAsync(It.IsAny<Func<Task<HttpResponseMessage>>>()))
            .Callback<Func<Task<HttpResponseMessage>>>(func => capturedFunc = func)
            .ReturnsAsync(successResponse);

        // Act
        await service.Convert(100, Currencies.AUD, Currencies.USD);

        // Verify that the retry policy is receiving an API call handler.
        Assert.NotNull(capturedFunc);

        // Verify that retyr policy is calling IHttpRetryPolicyService.ExecuteWithRetryAsync.
        mockRetryPolicyService.Verify(
            x => x.ExecuteWithRetryAsync(It.IsAny<Func<Task<HttpResponseMessage>>>()),
            Times.Once);
    }
}