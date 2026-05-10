using JsonPlaceholderTests.Infrastructure;
using JsonPlaceholderTests.Models.Requests;
using JsonPlaceholderTests.Models.Responses;

namespace JsonPlaceholderTests.Clients;

public class PostsClient : BaseApiClient
{
    public PostsClient(HttpClient httpClient) : base(httpClient)
    {
    }

    public Task<ApiResponse<List<PostResponse>>> GetPostsAsync()
        => GetAsync<List<PostResponse>>("/posts");

    public Task<ApiResponse<PostResponse>> GetPostByIdAsync(int id)
        => GetAsync<PostResponse>($"/posts/{id}");

    public Task<ApiResponse<PostResponse>> CreatePostAsync(CreatePostRequest request)
        => PostAsync<PostResponse>("/posts", request);

    public Task<ApiResponse<PostResponse>> UpdatePostAsync(int id, UpdatePostRequest request)
        => PutAsync<PostResponse>($"/posts/{id}", request);

    public Task<ApiResponse<string>> DeletePostAsync(int id)
        => DeleteAsync($"/posts/{id}");
}