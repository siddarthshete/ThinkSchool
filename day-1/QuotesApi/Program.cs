using QuotesApi.Endpoints;
using QuotesApi.Extensions;
using QuotesApi.Infrastructure;
using QuotesApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Register infrastructure and dependencies
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Global exception handling
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Apply EF Core migrations before accepting requests
await app.Services.ApplyMigrationsAsync();

// Map API endpoints
app.MapQuoteEndpoints();

app.Run();