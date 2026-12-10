var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();       // generates an OpenAPI (Swagger) document
builder.Services.AddHealthChecks();  // built-in health check service

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                // serves /openapi/v1.json in dev only
}

app.MapHealthChecks("/health");      // liveness probe, used later by Kubernetes (wk10+)
app.MapGet("/", () => Results.Ok(new { service = "hookline", version = "0.1.0" }));

app.Run();