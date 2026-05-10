using JsonPlaceholderTests.Clients;
using JsonPlaceholderTests.Configuration;
using NUnit.Framework;

namespace JsonPlaceholderTests.Base;

public abstract class BaseTest
{
    protected HttpClient HttpClient = null!;
    protected PostsClient PostsClient = null!;

    [SetUp]
    public void SetUp()
    {
        var settings = ConfigurationProvider.GetApiSettings();

        HttpClient = new HttpClient
        {
            BaseAddress = new Uri(settings.BaseUrl)
        };

        PostsClient = new PostsClient(HttpClient);
    }

    [TearDown]
    public void TearDown()
    {
        HttpClient.Dispose();
    }
}