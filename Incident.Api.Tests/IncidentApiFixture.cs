using Incident.Api.Incidents;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Incident.Api.Tests;

// Starts a temporary PostgreSQL container for the tests and deletes it afterwards.
// It uses its own random port, so it never touches your development database.
public class IncidentApiFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres =
        new PostgreSqlBuilder("pgvector/pgvector:pg17").Build();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        await using var api = StartApi();
        await using var scope = api.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IncidentDbContext>().Database.MigrateAsync();
    }

    public WebApplicationFactory<Program> StartApi() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:IncidentDb", _postgres.GetConnectionString()));

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();
}
