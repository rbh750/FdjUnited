namespace Common.Entities;

public class ApiSettings
{
    public string ConfigurationKey = "Api";
    public string BaseUrl { get; set; } = default!;
    public string Key { get; set; } = default!;
    public int RetryCount { get; set; }
    public int RetryDelaySeconds { get; set; }  
    public int TimeoutSeconds { get; set; }
}
