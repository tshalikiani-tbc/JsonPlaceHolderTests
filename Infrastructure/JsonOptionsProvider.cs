using System.Text.Json;

namespace JsonPlaceholderTests.Infrastructure;

public static class JsonOptionsProvider
{
    public static JsonSerializerOptions Default => new()
    {
        PropertyNameCaseInsensitive = true
    };
}