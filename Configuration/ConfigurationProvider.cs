using Microsoft.Extensions.Configuration;

namespace JsonPlaceholderTests.Configuration;

public static class ConfigurationProvider
{
    public static ApiSettings GetApiSettings()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = configuration.GetSection("ApiSettings").Get<ApiSettings>();

        if (settings is null || string.IsNullOrWhiteSpace(settings.BaseUrl))
        {
            throw new InvalidOperationException(
                "ApiSettings:BaseUrl is missing from appsettings.json");
        }

        return settings;
    }
}