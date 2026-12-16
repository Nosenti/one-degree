using System.Net;
using System.Net.Http.Json;
using OneDegree.Application.Profiles;

namespace OneDegree.Api.IntegrationTests.Profiles;

public sealed class ProfileEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Created_profile_can_be_read_back()
    {
        var ct = TestContext.Current.CancellationToken;

        var create = await _client.PostAsJsonAsync(
            "/api/profiles", new { displayName = "Maya", tagline = "Ceramicist", interests = new[] { "pottery", "Pottery" } }, ct);
        create.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await create.Content.ReadFromJsonAsync<ProfileResponse>(ct);

        var fetched = await _client.GetFromJsonAsync<ProfileResponse>(create.Headers.Location, ct);

        fetched.ShouldNotBeNull();
        fetched.Id.ShouldBe(created!.Id);
        fetched.Interests.ShouldBe(["pottery"]);
    }

    [Fact]
    public async Task Invalid_profile_returns_problem_details()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/profiles", new { displayName = "", interests = Array.Empty<string>() }, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
    }

    [Fact]
    public async Task Unknown_profile_returns_404()
    {
        var response = await _client.GetAsync($"/api/profiles/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Readiness_reports_healthy_when_database_is_up()
    {
        var response = await _client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
