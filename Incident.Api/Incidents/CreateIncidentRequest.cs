namespace Incident.Api.Incidents;

// Severity is a string here so that an invalid value reaches Validate()
// and the caller gets an error that names the field.
public record CreateIncidentRequest(string? Title, string? Description, string? Severity)
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(Title))
        {
            errors["title"] = ["Title is required."];
        }

        if (ParseSeverity() is null)
        {
            errors["severity"] = ["Severity must be Low, Medium or High."];
        }

        return errors;
    }

    // Compares names explicitly because Enum.TryParse would also accept numbers such as "1".
    public Severity? ParseSeverity() => Severity?.ToLowerInvariant() switch
    {
        "low" => Incidents.Severity.Low,
        "medium" => Incidents.Severity.Medium,
        "high" => Incidents.Severity.High,
        _ => null
    };
}
