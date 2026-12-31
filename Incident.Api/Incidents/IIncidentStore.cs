namespace Incident.Api.Incidents;

// Async so that a database can replace the in-memory store without changing the endpoints.
public interface IIncidentStore
{
    Task AddAsync(IncidentRecord incident, CancellationToken cancellationToken);

    Task<IncidentRecord?> FindAsync(Guid id, CancellationToken cancellationToken);
}
