using Common.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services;

namespace Extensions
{
    public static class CommonServiceRegistrar
    {
        private static IConfigurationRoot? config = null;
        private static IConfigurationSection? apiSection = null;

        // Service injection extension method.
        public static IServiceCollection AddCommonServiceModules(this IServiceCollection services, string configFileName = "appsettings.json")
        {
            config = new ConfigurationBuilder()
             .AddJsonFile(configFileName, optional: true, reloadOnChange: true)
             .AddEnvironmentVariables()
             .Build()
             ?? throw new ArgumentException("Cannot bind the Root configuration section.");

            apiSection = config.GetSection("Api")
                ?? throw new ArgumentException("Cannot bind the Api configuration section.");

            AddApiServices(services);

            return services;
        }

        private static void AddApiServices(IServiceCollection services)
        {
            ApiSettings apiSettings = new();
            apiSection!.Bind(apiSettings);

            string serviceName = "Currency converter:";

            var error = apiSettings switch
            {
                { BaseUrl: "" } => $"{serviceName} base URL is required",
                { Key: "" } => $"{serviceName} API key is required",
                { RetryCount: < 1 or > 5 } => $"{serviceName} retry count must be between 1 and 5",
                { RetryDelaySeconds: < 1 or > 3 } => $"{serviceName} retry delay must be between 1 and 3 seconds",
                { TimeoutSeconds: <= 0 } => $"{serviceName} timeout seconds must be greater than 0",
                _ => null
            };

            if (error != null)
            {
                throw new ArgumentException($"CommonServiceRegistrar.AddCommonServiceModules: {error}");
            }

            services.Configure<ApiSettings>(options =>
            {
                options.BaseUrl = apiSettings.BaseUrl;
                options.Key = apiSettings.Key;
                options.RetryCount = apiSettings.RetryCount;
                options.RetryDelaySeconds = apiSettings.RetryDelaySeconds;
                options.TimeoutSeconds = apiSettings.TimeoutSeconds;
            });


            services.AddScoped<IHttpRetryPolicyService, HttpRetryPolicyService>();
            services.AddScoped<ICurrencyConverterService, CurrencyConverterService>();

            // Configure HTTP client for the currency converter service
            services.AddHttpClient<ICurrencyConverterService, CurrencyConverterService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(apiSettings.TimeoutSeconds);
                client.DefaultRequestHeaders.Add("User-Agent", "CurrencyConverter/1.0");
            });
        }
    }
}
