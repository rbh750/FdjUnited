using Microsoft.Extensions.DependencyInjection;
using Extensions;

namespace Tests;

// Use Xunit.DependencyInjection
// https://github.com/pengweiqhca/Xunit.DependencyInjection
public class Startup
{
    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddCommonServiceModules("appsettings.json");
    }
}