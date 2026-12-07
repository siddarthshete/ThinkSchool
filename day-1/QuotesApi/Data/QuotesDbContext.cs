using Microsoft.EntityFrameworkCore;
using QuotesApi.Models;

namespace QuotesApi.Data;

public class QuotesDbContext(
    DbContextOptions<QuotesDbContext> options
) : DbContext(options)
{
    public DbSet<Quote> Quotes => Set<Quote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Quote>(entity =>
        {
            entity.HasKey(q => q.Id);

            entity.Property(q => q.Author)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(q => q.Text)
                .IsRequired()
                .HasMaxLength(4000);

            entity.Property(q => q.CreatedAtUtc)
                .IsRequired();
        });
    }
}