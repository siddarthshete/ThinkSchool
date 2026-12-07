using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuotesApi.Data;
using QuotesApi.Models;

namespace QuotesApi.Repositories;

public class QuoteRepository(
    QuotesDbContext db,
    ILogger<QuoteRepository> logger
) : IQuoteRepository
{
    public async Task<(IReadOnlyList<Quote>, int)>
        GetPageAsync(int page, int size, CancellationToken ct)
    {
        var query = db.Quotes.AsNoTracking()
            .OrderBy(q => q.Id);

        var total = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        logger.LogInformation(
            "Retrieved {Count} quotes for page {Page}",
            items.Count, page);

        return (items, total);
    }

    public async Task<Quote?> GetByIdAsync(
        int id, CancellationToken ct)
    {
        return await db.Quotes
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == id, ct);
    }

    public async Task<Quote> AddAsync(
        Quote quote, CancellationToken ct)
    {
        db.Quotes.Add(quote);

        await db.SaveChangesAsync(ct);

        logger.LogInformation(
            "Created quote with ID {QuoteId}", quote.Id);

        return quote;
    }

    public async Task<bool> DeleteAsync(
        int id, CancellationToken ct)
    {
        var quote = await db.Quotes
            .FirstOrDefaultAsync(q => q.Id == id, ct);

        if (quote is null)
            return false;

        db.Quotes.Remove(quote);

        await db.SaveChangesAsync(ct);

        logger.LogInformation(
            "Deleted quote with ID {QuoteId}", id);

        return true;
    }
}