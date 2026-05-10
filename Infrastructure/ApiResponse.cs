using System.Net;

namespace JsonPlaceholderTests.Infrastructure;

public class ApiResponse<T>
{
    public HttpStatusCode StatusCode { get; init; }
    public T? Data { get; init; }
    public string RawBody { get; init; } = string.Empty;

    public bool IsSuccessStatusCode =>
        (int)StatusCode >= 200 && (int)StatusCode <= 299;
}