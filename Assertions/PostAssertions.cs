using System.Net;
using JsonPlaceholderTests.Models.Responses;
using JsonPlaceholderTests.Models.Requests;
using JsonPlaceholderTests.Infrastructure;
using NUnit.Framework;

namespace JsonPlaceHolderTests.Assertions;

public static class PostAssertions
{
    public static void AssertValidPost(PostResponse post)
    {
        Assert.Multiple(() =>
        {
            Assert.That(post.Id, Is.GreaterThan(0),
                "Post id should be greater than 0.");
            Assert.That(post.UserId, Is.GreaterThan(0),
                "Post userId should be greater than 0.");
            Assert.That(post.Title, Is.Not.Null.And.Not.Empty,
                "Post title should not be null or empty.");
            Assert.That(post.Body, Is.Not.Null.And.Not.Empty,
                "Post body should not be null or empty.");
        });
    }

    public static void AssertCreatedPostResponse(ApiResponse<PostResponse> response, CreatePostRequest request)
    {
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.UserId, Is.EqualTo(request.UserId));
            Assert.That(response.Data.Title, Is.EqualTo(request.Title));
            Assert.That(response.Data.Body, Is.EqualTo(request.Body));
            Assert.That(response.Data.Id, Is.GreaterThan(0));
        });
    }
    public static void AssertValidPostsCollectionResponse(ApiResponse<List<PostResponse>> response)
    {
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
                "GET /posts should return 200 OK.");
            Assert.That(response.Data, Is.Not.Null,
                "Response data should not be null.");
            Assert.That(response.Data, Is.Not.Empty,
                "Response data should contain at least one post.");
        });
    }
    public static void AssertUpdatedPostResponse(ApiResponse<PostResponse> response, UpdatePostRequest request)
    {
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Id, Is.EqualTo(request.Id));
            Assert.That(response.Data.UserId, Is.EqualTo(request.UserId));
            Assert.That(response.Data.Title, Is.EqualTo(request.Title));
            Assert.That(response.Data.Body, Is.EqualTo(request.Body));
        });
    }
    public static void AssertPostByIdResponse(ApiResponse<PostResponse> response, int expectedId)
    {
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Id, Is.EqualTo(expectedId));
        });

        AssertValidPost(response.Data!);
    }
}