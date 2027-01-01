using System.Net;
using System.Net.Http.Json;
using System.Text;
using Incident.Api.Incidents;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Incident.Api.Tests;

// The real API runs in memory and receives actual HTTP requests, backed by a real PostgreSQL database.
public class IncidentEndpointsTests(IncidentApiFixture fixture) : IClassFixture<IncidentApiFixture>, IDisposable
{
    private readonly WebApplicationFactory<Program> _api = fixture.StartApi();
    private HttpClient? _client;

    private HttpClient Client => _client ??= _api.CreateClient();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task Created_incident_can_be_read_back()
    {
        var response = await Client.PostAsJsonAsync("/incidents", new
        {
            title = "Checkout is slow",
            description = "Requests take over 10 seconds",
            severity = "high"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("\"severity\":\"High\"", await response.Content.ReadAsStringAsync());

        var created = await response.Content.ReadFromJsonAsync<IncidentRecord>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("Checkout is slow", created.Title);
        Assert.Equal("Requests take over 10 seconds", created.Description);
        Assert.Equal(Severity.High, created.Severity);

        var found = await Client.GetFromJsonAsync<IncidentRecord>(response.Headers.Location);
        Assert.Equal(created, found);
    }

    [Fact]
    public async Task Incident_survives_an_api_restart()
    {
        var response = await Client.PostAsJsonAsync("/incidents", new { title = "Disk full", severity = "Medium" });
        var created = await response.Content.ReadFromJsonAsync<IncidentRecord>();
        _api.Dispose();

        await using var restartedApi = fixture.StartApi();
        var found = await restartedApi.CreateClient().GetFromJsonAsync<IncidentRecord>(response.Headers.Location);

        Assert.NotNull(created);
        Assert.Equal(created, found);
    }

    [Fact]
    public async Task Description_is_optional()
    {
        var response = await Client.PostAsJsonAsync("/incidents", new { title = "Disk full", severity = "Low" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Missing_or_blank_title_is_rejected(string? title)
    {
        var response = await Client.PostAsJsonAsync("/incidents", new { title, severity = "Low" });

        await AssertOnlyInvalidFieldAsync(response, "title");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Urgent")]
    [InlineData("1")]
    public async Task Missing_or_invalid_severity_is_rejected(string? severity)
    {
        var response = await Client.PostAsJsonAsync("/incidents", new { title = "Disk full", severity });

        await AssertOnlyInvalidFieldAsync(response, "severity");
    }

    [Fact]
    public async Task Severity_sent_as_a_json_number_is_rejected()
    {
        var body = new StringContent("""{"title":"Disk full","severity":1}""", Encoding.UTF8, "application/json");

        var response = await Client.PostAsync("/incidents", body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_id_returns_not_found()
    {
        var response = await Client.GetAsync($"/incidents/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task AssertOnlyInvalidFieldAsync(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal([field], problem.Errors.Keys);
    }
}
