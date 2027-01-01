namespace Incident.Api.Incidents;

// The endpoints depend on this interface, so they do not know which database is used.
public interface IIncidentStore
{
    Task AddAsync(IncidentRecord incident, CancellationToken cancellationToken);

    Task<IncidentRecord?> FindAsync(Guid id, CancellationToken cancellationToken);
}
