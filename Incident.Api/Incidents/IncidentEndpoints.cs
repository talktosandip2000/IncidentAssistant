using Microsoft.AspNetCore.Http.HttpResults;

namespace Incident.Api.Incidents;

public static class IncidentEndpoints
{
    public static void MapIncidentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/incidents", CreateAsync).WithName("CreateIncident");
        app.MapGet("/incidents/{id:guid}", GetAsync).WithName("GetIncident");
    }

    private static async Task<Results<Created<IncidentRecord>, ValidationProblem>> CreateAsync(
        CreateIncidentRequest request,
        IIncidentStore store,
        CancellationToken cancellationToken)
    {
        var errors = request.Validate();
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        // PostgreSQL stores microseconds but .NET is more precise. Dropping the extra digits here
        // means POST and GET return exactly the same time.
        var now = DateTimeOffset.UtcNow;
        var createdAt = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMicrosecond));

        // Validate() has confirmed that the title and severity are present.
        var incident = new IncidentRecord(
            Guid.NewGuid(),
            request.Title!,
            request.Description,
            request.ParseSeverity()!.Value,
            createdAt);

        await store.AddAsync(incident, cancellationToken);

        return TypedResults.Created($"/incidents/{incident.Id}", incident);
    }

    private static async Task<Results<Ok<IncidentRecord>, NotFound>> GetAsync(
        Guid id,
        IIncidentStore store,
        CancellationToken cancellationToken)
    {
        var incident = await store.FindAsync(id, cancellationToken);
        return incident is null ? TypedResults.NotFound() : TypedResults.Ok(incident);
    }
}
