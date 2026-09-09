using JobTracker.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI service generates documentation.
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Serve an OpenAPI endpoint.
    app.MapOpenApi();
}

// If a client requests HTTP redirect them to HTTPS.
app.UseHttpsRedirection();

// Routing
app.MapGet("/", () => "Job Tracker API");
app.MapPost("/api/jobs", Endpoints.AddJob);
app.MapDelete("/api/jobs/{id}", Endpoints.DeleteJob);

app.Run();