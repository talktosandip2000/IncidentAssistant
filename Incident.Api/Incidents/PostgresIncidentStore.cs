using Microsoft.EntityFrameworkCore;

namespace Incident.Api.Incidents;

public class PostgresIncidentStore(IncidentDbContext db) : IIncidentStore
{
    public async Task AddAsync(IncidentRecord incident, CancellationToken cancellationToken)
    {
        db.Incidents.Add(incident);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<IncidentRecord?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        // Read-only, so EF Core does not need to track changes to the result.
        db.Incidents.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
}
