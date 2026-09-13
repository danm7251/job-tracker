using JobTracker.Api.Endpoints;
using JobTracker.Api.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI service generates documentation.
builder.Services.AddOpenApi();

// Pull connection string from configuration and connect to DB.
var connectionString = builder.Configuration.GetConnectionString("Database");
builder.Services.AddDbContext<JobTrackerDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Serve an OpenAPI endpoint.
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// If a client requests HTTP redirect them to HTTPS.
app.UseHttpsRedirection();

// Routing
app.MapGet("/", () => "Job Tracker API");
app.MapPost("/api/jobs", Endpoints.AddJob);
app.MapDelete("/api/jobs/{id}", Endpoints.DeleteJob);

app.Run();