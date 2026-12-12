using System.Net;
using RestSharp;
using RestSharp.Authenticators;
using StorySpoilExamDec26.DTO;

namespace StorySpoilExamDec26;

[TestFixture]
public class StorySpoilTests
{
    private const string BaseUrl = "http://144.91.123.158:100";
    private const string Username = "avalkanova";
    private const string Password = "test123";

    private static RestClient client = null!;
    private static string? storyId;

    [OneTimeSetUp]
    public async Task Authenticate()
    {
        var loginClient = new RestClient(BaseUrl);
        var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
        loginRequest.AddJsonBody(new { userName = Username, password = Password });

        RestResponse<AuthenticationDTO> loginResponse = await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);

        Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), loginResponse.Content);
        Assert.That(loginResponse.Data?.AccessToken, Is.Not.Null.And.Not.Empty);

        client = new RestClient(new RestClientOptions(BaseUrl)
        {
            Authenticator = new JwtAuthenticator(loginResponse.Data!.AccessToken!)
        });
    }

    [OneTimeTearDown]
    public void DisposeClient()
    {
        client.Dispose();
    }

    [Test, Order(1)]
    public async Task CreateStory_WithRequiredFields_ShouldSucceed()
    {
        var request = new RestRequest("/api/Story/Create", Method.Post);
        request.AddJsonBody(new StoryDTO
        {
            Title = "VsCode Story",
            Description = "Story created by an automated test"
        });

        RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), response.Content);
        Assert.That(response.Data?.StoryId, Is.Not.Null.And.Not.Empty);
        Assert.That(response.Data?.Msg, Is.EqualTo("Successfully created!"));

        storyId = response.Data!.StoryId;
    }

    [Test, Order(2)]
    public async Task EditStory_ShouldSucceed()
    {
        var request = new RestRequest("/api/Story/Edit/{storyId}", Method.Put);
        request.AddUrlSegment("storyId", storyId!);
        request.AddJsonBody(new StoryDTO
        {
            Title = "Edited VSCode story",
            Description = "Story edited by an automated test"
        });

        RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
        Assert.That(response.Data?.Msg, Is.EqualTo("Successfully edited"));
    }

    [Test, Order(3)]
    public async Task GetAllStories_ShouldReturnNonEmptyArray()
    {
        var request = new RestRequest("/api/Story/All", Method.Get);

        RestResponse<List<StoryDTO>> response = await client.ExecuteAsync<List<StoryDTO>>(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
        Assert.That(response.Data, Is.Not.Null.And.Not.Empty);
    }

    [Test, Order(4)]
    public async Task DeleteStory_ShouldSucceed()
    {
        var request = new RestRequest("/api/Story/Delete/{storyId}", Method.Delete);
        request.AddUrlSegment("storyId", storyId!);

        RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
        Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));

    }

    [Test, Order(5)]
    public async Task CreateStory_WithoutRequiredFields_ShouldFail()
    {
        var request = new RestRequest("/api/Story/Create", Method.Post);
        request.AddJsonBody(new StoryDTO
        {
            Title = "",
            Description = ""
        });

        RestResponse response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);

    }

    [Test, Order(6)]
    public async Task EditNonExistingStory_ShouldFail()
    {
        var request = new RestRequest("/api/Story/Edit/{storyId}", Method.Put);
        request.AddUrlSegment("storyId", "invalidId");
        request.AddJsonBody(new StoryDTO
        {
            Title = "Edited story",
            Description = "Story edited by an automated test"
        });

        RestResponse response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), response.Content);
        Assert.That(response.Content, Does.Contain("No spoilers"));
    }

    [Test, Order(7)]
    public async Task DeleteNonExistingStory_ShouldFail()
    {
        var request = new RestRequest("/api/Story/Delete/{storyId}", Method.Delete);
        request.AddUrlSegment("storyId", "invalidId");

        RestResponse response = await client.ExecuteAsync(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
        Assert.That(response.Content, Does.Contain("Unable to delete this story spoiler!"));

    }
}
