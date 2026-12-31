using System.Text.Json.Serialization;

namespace Incident.Api.Incidents;

// Written to JSON as "Low", "Medium" or "High" instead of 0, 1 or 2.
[JsonConverter(typeof(JsonStringEnumConverter<Severity>))]
public enum Severity
{
    Low,
    Medium,
    High
}

public record IncidentRecord(
    Guid Id,
    string Title,
    string? Description,
    Severity Severity,
    DateTimeOffset CreatedAt);
