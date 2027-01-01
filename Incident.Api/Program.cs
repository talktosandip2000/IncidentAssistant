using Incident.Api.Incidents;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// The connection string contains a password, so it comes from user secrets, not appsettings.json.
var connectionString = builder.Configuration.GetConnectionString("IncidentDb")
    ?? throw new InvalidOperationException("Connection string 'IncidentDb' is missing. Set it with 'dotnet user-secrets'.");

builder.Services.AddDbContext<IncidentDbContext>(options => options.UseNpgsql(connectionString));

// Scoped: one store per request, because it uses DbContext, which is not safe to share between requests.
builder.Services.AddScoped<IIncidentStore, PostgresIncidentStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapIncidentEndpoints();

app.Run();
