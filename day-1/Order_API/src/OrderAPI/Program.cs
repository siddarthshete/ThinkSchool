using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using OrderApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOrderApiServices(builder.Configuration);

var app = builder.Build();

// Ensure database is created and seed minimal data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    await db.Database.EnsureCreatedAsync();

    if (!db.Customers.Any())
    {
        db.Customers.AddRange(
            new OrderApi.Models.Customer { Id = 1, Name = "Alice", Email = "alice@example.com", IsVip = true },
            new OrderApi.Models.Customer { Id = 2, Name = "Bob", Email = "bob@example.com", IsVip = false }
        );
        db.Products.AddRange(
            new OrderApi.Models.Product { Id = 101, Name = "Widget", Price = 10, StockQuantity = 100 },
            new OrderApi.Models.Product { Id = 102, Name = "Gadget", Price = 25, StockQuantity = 50 }
        );
        db.Coupons.AddRange(
            new OrderApi.Models.Coupon { Id = 1, Code = "SAVE10", DiscountPercentage = 10, IsActive = true }
        );
        await db.SaveChangesAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();