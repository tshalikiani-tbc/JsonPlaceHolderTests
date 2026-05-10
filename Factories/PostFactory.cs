using JsonPlaceholderTests.Models.Requests;

namespace JsonPlaceholderTests.Factories;

public static class PostFactory
{
    public static CreatePostRequest CreatePostRequest() => new()
    {
        UserId = 1,
        Title = "Test title",
        Body = "Test body"
    };

    public static UpdatePostRequest UpdatePostRequest(int id = 1) => new()
    {
        Id = id,
        UserId = 1,
        Title = "Updated title",
        Body = "Updated body"
    };
}