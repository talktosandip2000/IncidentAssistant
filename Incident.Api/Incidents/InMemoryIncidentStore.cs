using System.Collections.Concurrent;

namespace Incident.Api.Incidents;

// Incidents are lost when the API restarts.
public class InMemoryIncidentStore : IIncidentStore
{
    // Several requests can use the store at once, so a normal Dictionary would not be safe.
    private readonly ConcurrentDictionary<Guid, IncidentRecord> _incidents = new();

    public Task AddAsync(IncidentRecord incident, CancellationToken cancellationToken)
    {
        _incidents[incident.Id] = incident;
        return Task.CompletedTask;
    }

    public Task<IncidentRecord?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_incidents.GetValueOrDefault(id));
}
