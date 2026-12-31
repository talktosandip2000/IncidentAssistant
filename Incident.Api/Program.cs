using Incident.Api.Incidents;

var builder = WebApplication.CreateBuilder(args);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Singleton: every request must share the same in-memory data.
builder.Services.AddSingleton<IIncidentStore, InMemoryIncidentStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapIncidentEndpoints();

app.Run();
