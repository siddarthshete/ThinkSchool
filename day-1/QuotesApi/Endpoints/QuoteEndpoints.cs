using QuotesApi.Models;
using QuotesApi.Repositories;

namespace QuotesApi.Endpoints;

public static class QuoteEndpoints
{
    public static IEndpointRouteBuilder MapQuoteEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/quotes")
            .WithTags("Quotes");

        group.MapGet("/", GetAllAsync);
        group.MapPost("/", CreateAsync);
        group.MapGet("/{id:int}", GetByIdAsync);
        group.MapDelete("/{id:int}", DeleteAsync);

        return app;
    }

    private static async Task<IResult> GetAllAsync(
        int page,
        int size,
        IQuoteRepository repository,
        CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();

        if (page < 1)
            errors["page"] = ["Page must be at least 1."];

        if (size < 1 || size > 100)
            errors["size"] = ["Size must be between 1 and 100."];

        if (errors.Count > 0)
            return Results.ValidationProblem(errors);

        var (items, total) =
            await repository.GetPageAsync(page, size, ct);

        return Results.Ok(new
        {
            page,
            size,
            total,
            items
        });
    }

    private static async Task<IResult> CreateAsync(
        CreateQuoteRequest request,
        IQuoteRepository repository,
        ILogger<Program> logger,
        CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Author))
            errors["author"] = ["Author is required."];
        else if (request.Author.Trim().Length > 120)
            errors["author"] = ["Author cannot exceed 120 characters."];

        if (string.IsNullOrWhiteSpace(request.Text))
            errors["text"] = ["Quote text is required."];
        else if (request.Text.Trim().Length > 4000)
            errors["text"] = ["Quote cannot exceed 4000 characters."];

        if (errors.Count > 0)
            return Results.ValidationProblem(errors);

        var quote = new Quote
        {
            Author = request.Author!.Trim(),
            Text = request.Text!.Trim()
        };

        var created = await repository.AddAsync(quote, ct);

        logger.LogInformation(
            "Quote created: {QuoteId}", created.Id);

        return Results.Created(
            $"/api/quotes/{created.Id}", created);
    }

    private static async Task<IResult> GetByIdAsync(
        int id,
        IQuoteRepository repository,
        CancellationToken ct)
    {
        var quote = await repository.GetByIdAsync(id, ct);

        return quote is null
            ? Results.NotFound()
            : Results.Ok(quote);
    }

    private static async Task<IResult> DeleteAsync(
        int id,
        IQuoteRepository repository,
        CancellationToken ct)
    {
        var deleted = await repository.DeleteAsync(id, ct);

        return deleted
            ? Results.NoContent()
            : Results.NotFound();
    }
}