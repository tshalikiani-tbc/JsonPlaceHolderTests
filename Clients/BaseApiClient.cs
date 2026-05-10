using System.Net;
using System.Text;
using System.Text.Json;
using JsonPlaceholderTests.Infrastructure;
using NUnit.Framework;

namespace JsonPlaceholderTests.Clients;

public abstract class BaseApiClient
{
    protected readonly HttpClient HttpClient;

    protected BaseApiClient(HttpClient httpClient)
    {
        HttpClient = httpClient;
    }

    protected async Task<ApiResponse<T>> GetAsync<T>(string endpoint)
    {
        LogRequest(HttpMethod.Get, endpoint);

        var response = await HttpClient.GetAsync(endpoint);
        return await BuildResponse<T>(response, HttpMethod.Get, endpoint);
    }

    protected async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object payload)
    {
        var json = JsonSerializer.Serialize(payload);

        LogRequest(HttpMethod.Post, endpoint, json);

        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await HttpClient.PostAsync(endpoint, content);

        return await BuildResponse<T>(response, HttpMethod.Post, endpoint);
    }

    protected async Task<ApiResponse<T>> PutAsync<T>(string endpoint, object payload)
    {
        var json = JsonSerializer.Serialize(payload);

        LogRequest(HttpMethod.Put, endpoint, json);

        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await HttpClient.PutAsync(endpoint, content);

        return await BuildResponse<T>(response, HttpMethod.Put, endpoint);
    }

    protected async Task<ApiResponse<string>> DeleteAsync(string endpoint)
    {
        LogRequest(HttpMethod.Delete, endpoint);

        var response = await HttpClient.DeleteAsync(endpoint);
        var rawBody = await response.Content.ReadAsStringAsync();

        LogResponse(response.StatusCode, rawBody);

        return new ApiResponse<string>
        {
            StatusCode = response.StatusCode,
            Data = rawBody,
            RawBody = rawBody
        };
    }

    private static async Task<ApiResponse<T>> BuildResponse<T>(
        HttpResponseMessage response,
        HttpMethod method,
        string endpoint)
    {
        var rawBody = await response.Content.ReadAsStringAsync();

        LogResponse(response.StatusCode, rawBody);

        T? data = default;

        if (!string.IsNullOrWhiteSpace(rawBody))
        {
            data = JsonSerializer.Deserialize<T>(rawBody, JsonOptionsProvider.Default);
        }

        return new ApiResponse<T>
        {
            StatusCode = response.StatusCode,
            Data = data,
            RawBody = rawBody
        };
    }

    private static void LogRequest(HttpMethod method, string endpoint, string? requestBody = null)
    {
        TestContext.Out.WriteLine("========== API REQUEST ==========");
        TestContext.Out.WriteLine($"Method: {method}");
        TestContext.Out.WriteLine($"Endpoint: {endpoint}");

        if (!string.IsNullOrWhiteSpace(requestBody))
        {
            TestContext.Out.WriteLine("Request Body:");
            TestContext.Out.WriteLine(requestBody);
        }
    }

    private static void LogResponse(HttpStatusCode statusCode, string rawBody)
    {
        TestContext.Out.WriteLine("========== API RESPONSE ==========");
        TestContext.Out.WriteLine($"Status Code: {(int)statusCode} ({statusCode})");

        if (!string.IsNullOrWhiteSpace(rawBody))
        {
            TestContext.Out.WriteLine("Response Body:");
            TestContext.Out.WriteLine(rawBody);
        }

        TestContext.Out.WriteLine("=================================");
    }
}