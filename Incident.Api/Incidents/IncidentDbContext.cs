using Microsoft.EntityFrameworkCore;

namespace Incident.Api.Incidents;

public class IncidentDbContext(DbContextOptions<IncidentDbContext> options) : DbContext(options)
{
    public DbSet<IncidentRecord> Incidents => Set<IncidentRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IncidentRecord>(incident =>
        {
            // Lowercase names, because PostgreSQL needs quotes around names with capitals.
            incident.ToTable("incidents");
            incident.HasKey(i => i.Id);
            incident.Property(i => i.Id).HasColumnName("id").ValueGeneratedNever();
            incident.Property(i => i.Title).HasColumnName("title");
            incident.Property(i => i.Description).HasColumnName("description");
            // Stored as "High" rather than 2, so the table is readable
            // and reordering the enum cannot change old data.
            incident.Property(i => i.Severity).HasColumnName("severity").HasConversion<string>();
            incident.Property(i => i.CreatedAt).HasColumnName("created_at");
        });
    }
}
