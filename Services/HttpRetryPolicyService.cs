using Microsoft.Extensions.Options;
using Polly;
using Common.Entities;

namespace Services;

public interface IHttpRetryPolicyService
{
    IAsyncPolicy<HttpResponseMessage> GetRetryPolicy();
    Task<HttpResponseMessage> ExecuteWithRetryAsync(Func<Task<HttpResponseMessage>> operation);
}

// A wrapper around Polly's retry policy for HTTP requests.
// Hanving this class a separate service allows for better unit teting and separation of concerns.

public class HttpRetryPolicyService(IOptions<ApiSettings> apiSettings) : IHttpRetryPolicyService
{
    private readonly IAsyncPolicy<HttpResponseMessage> _retryPolicy = Policy
            .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .Or<HttpRequestException>()
            .WaitAndRetryAsync(
                retryCount: apiSettings.Value.RetryCount,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(apiSettings.Value.RetryDelaySeconds),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    // For debugging purposes, log the retry attempt.
                    Console.WriteLine($"HTTP Retry {retryCount} after {timespan} seconds for operation: {context.OperationKey ?? "Unknown"}");
                });

    public IAsyncPolicy<HttpResponseMessage> GetRetryPolicy() => _retryPolicy;

    // Executes an operation that returns a HttpResponseMessage with the retry policy applied.
    public async Task<HttpResponseMessage> ExecuteWithRetryAsync(Func<Task<HttpResponseMessage>> operation) => await _retryPolicy.ExecuteAsync(operation);
}