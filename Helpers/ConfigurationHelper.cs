using JsonPlaceholderTests.Configuration;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace JsonPlaceholderTests.Helpers;

public static class ConfigurationHelper
{
    public static ApiSettings LoadApiSettings()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = configuration.GetSection("ApiSettings").Get<ApiSettings>();

        if (settings == null || string.IsNullOrWhiteSpace(settings.BaseUrl))
        {
            throw new InvalidOperationException("ApiSettings:BaseUrl is missing from appsettings.json");
        }

        return settings;
    }
}