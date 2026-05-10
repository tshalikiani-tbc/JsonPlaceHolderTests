using System.Net;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using JsonPlaceholderTests.Base;
using JsonPlaceholderTests.Factories;
using Allure.Net.Commons;
using NUnit.Framework;
namespace JsonPlaceholderTests.Tests;

[TestFixture]
[AllureNUnit]
[AllureSuite("Posts API")]
public class PostsTests : BaseTest
{
    [Test]
    [Category("Regression")]
    [Category("Smoke")]
    [AllureSubSuite("GET /posts")]
    [AllureSeverity(SeverityLevel.normal)]
    public async Task GetPosts_Should_Return_200_And_100_Posts()
    {
        var response = await PostsClient.GetPostsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
                "GET /posts should return 200 OK.");
            Assert.That(response.Data, Is.Not.Null,
                "Response data should not be null.");
            Assert.That(response.Data!.Count, Is.EqualTo(100),
                "GET /posts should return exactly 100 posts.");
        });
    }

    [Test]
    [Category("Regression")]
    [AllureSubSuite("GET /posts/{id}")]
    [AllureSeverity(SeverityLevel.normal)]
    public async Task GetPostById_Should_Return_Specific_Post_When_Id_Exists()
    {
        var response = await PostsClient.GetPostByIdAsync(1);

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Id, Is.EqualTo(1));
            Assert.That(response.Data.UserId, Is.GreaterThan(0));
            Assert.That(response.Data.Title, Is.Not.Empty);
            Assert.That(response.Data.Body, Is.Not.Empty);
        });
    }

    [Test]
    [Category("Regression")]
    [Category("Negative")]
    [AllureSubSuite("GET /posts/{id}")]
    [AllureSeverity(SeverityLevel.critical)]
    public async Task GetPostById_Should_Return_404_When_Id_Does_Not_Exist()
    {
        var response = await PostsClient.GetPostByIdAsync(9999);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound),
            "GET /posts/9999 should return 404 Not Found.");
    }

    [Test]
    [Category("Regression")]
    [AllureSubSuite("POST /posts")]
    [AllureSeverity(SeverityLevel.critical)]
    public async Task CreatePost_Should_Return_201_And_Echo_Submitted_Data()
    {
        var request = PostFactory.CreatePostRequest();

        var response = await PostsClient.CreatePostAsync(request);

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

    [Test]
    [Category("Regression")]
    [Category("Smoke")]
    [AllureSubSuite("PUT /posts/{id}")]
    [AllureSeverity(SeverityLevel.critical)]
    public async Task UpdatePost_Should_Return_Updated_Data()
    {
        var request = PostFactory.UpdatePostRequest(1);

        var response = await PostsClient.UpdatePostAsync(1, request);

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

    [Test]
    [AllureSubSuite("DELETE /posts/{id}")]
    [AllureSeverity(SeverityLevel.normal)]
    public async Task DeletePost_Should_Return_200()
    {
        var response = await PostsClient.DeletePostAsync(1);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            "DELETE /posts/1 should return 200 OK.");
    }

    [Test]
    [Category("Regression")]
    [AllureSubSuite("DELETE /posts/{id}")]
    [AllureSeverity(SeverityLevel.normal)]    
    public async Task GetPosts_Should_Conform_To_Post_Response_Schema()
    {
    var response = await PostsClient.GetPostsAsync();

    Assert.Multiple(() =>
    {
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
            "GET /posts should return 200 OK.");
        Assert.That(response.Data, Is.Not.Null,
            "Response data should not be null.");
        Assert.That(response.Data, Is.Not.Empty,
            "Response data should contain at least one post.");
    });

    var firstPost = response.Data!.First();

    Assert.Multiple(() =>
    {
        Assert.That(firstPost.Id, Is.GreaterThan(0),
            "Post id should be greater than 0.");
        Assert.That(firstPost.UserId, Is.GreaterThan(0),
            "Post userId should be greater than 0.");
        Assert.That(firstPost.Title, Is.Not.Null.And.Not.Empty,
            "Post title should not be null or empty.");
        Assert.That(firstPost.Body, Is.Not.Null.And.Not.Empty,
            "Post body should not be null or empty.");
    });
}
}