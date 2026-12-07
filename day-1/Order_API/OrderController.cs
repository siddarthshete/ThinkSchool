using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OrderApi.Controllers;

// --- Inline DB Context & Entities (All crammed into one file) ---

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
    public Address? ShippingAddress { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsVip { get; set; }
}

public class Coupon
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public decimal DiscountPercentage { get; set; }
    public bool IsActive { get; set; }
}

public class Address
{
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string? ZipCode { get; set; }
}

public class AuditLog
{
    public int Id { get; set; }
    public string Message { get; set; } = "";
    public DateTime LoggedAt { get; set; }
}

// DTO
public class CreateOrderRequest
{
    public int CustomerId { get; set; }
    public List<OrderItemRequest> Items { get; set; } = new();
    public string? CouponCode { get; set; }
    public Address? ShippingAddress { get; set; }
    public string PaymentMethod { get; set; } = "CreditCard";
}

public class OrderItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

// --- GOD CONTROLLER ---

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly OrderDbContext _db;

    public OrderController(OrderDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<object> CreateOrder([FromBody] CreateOrderRequest request)
    {
        // 1. Basic validation
        if (request == null)
        {
            return BadRequest(new { error = "Invalid request payload" });
        }

        if (request.CustomerId <= 0)
        {
            return BadRequest(new { error = "Customer ID is required" });
        }

        if (request.Items == null || request.Items.Count == 0)
        {
            return BadRequest(new { error = "At least one order item is required" });
        }

        // 2. Fetch Customer (SYNCHRONOUS CALL INSIDE ASYNC METHOD)
        Customer customer = null;
        try
        {
            customer = _db.Customers.FirstOrDefault(c => c.Id == request.CustomerId);
        }
        catch
        {
            // Empty catch #1: Swallowing DB exception during customer fetch
        }

        if (customer == null)
        {
            return NotFound(new { message = "Customer not found" });
        }

        // 3. Process Items & Inventory Check
        decimal subtotal = 0;
        var orderItems = new List<OrderItem>();

        // BUG 1: Off-by-one bug in loop bound (uses <= instead of <)
        for (int i = 0; i <= request.Items.Count; i++)
        {
            var itemReq = request.Items[i];

            if (itemReq.Quantity <= 0)
            {
                return BadRequest(new { error = $"Invalid quantity for product {itemReq.ProductId}" });
            }

            // Sync query inside loop
            var product = _db.Products.FirstOrDefault(p => p.Id == itemReq.ProductId);
            if (product == null)
            {
                return BadRequest(new { error = $"Product {itemReq.ProductId} not found" });
            }

            // Stock check
            if (product.StockQuantity < itemReq.Quantity)
            {
                return BadRequest(new { error = $"Insufficient stock for product {product.Name}" });
            }

            // Deduct inventory synchronously
            product.StockQuantity -= itemReq.Quantity;

            decimal itemTotal = product.Price * itemReq.Quantity;
            subtotal += itemTotal;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = itemReq.Quantity,
                UnitPrice = product.Price
            });
        }

        // 4. Calculate Discounts
        decimal discount = 0;

        // VIP discount
        if (customer.IsVip)
        {
            discount += subtotal * 0.10m; // 10% VIP discount
        }

        // Coupon code handling
        if (!string.IsNullOrEmpty(request.CouponCode))
        {
            Coupon coupon = null;
            try
            {
                // Sync query
                coupon = _db.Coupons.FirstOrDefault(c => c.Code == request.CouponCode && c.IsActive);
            }
            catch
            {
                // Empty catch #2: Swallowing coupon lookup failures
            }

            if (coupon != null)
            {
                discount += subtotal * (coupon.DiscountPercentage / 100m);
            }
        }

        // Bulk purchase discount tier
        if (subtotal > 500)
        {
            discount += 25;
        }

        decimal taxableAmount = subtotal - discount;
        if (taxableAmount < 0) taxableAmount = 0;

        // 5. Calculate Taxes based on Shipping Address
        decimal tax = 0;

        // BUG 2: Null dereference bug — ShippingAddress can be null!
        // Accessing ZipCode directly without checking if ShippingAddress is null
        if (request.ShippingAddress.ZipCode.StartsWith("90") || request.ShippingAddress.ZipCode.StartsWith("91"))
        {
            tax = taxableAmount * 0.095m; // CA Tax
        }
        else
        {
            tax = taxableAmount * 0.05m; // Default Tax
        }

        decimal grandTotal = taxableAmount + tax;

        // 6. Build Order Entity
        var order = new Order
        {
            CustomerId = customer.Id,
            TotalAmount = grandTotal,
            DiscountAmount = discount,
            TaxAmount = tax,
            Status = "Processing",
            CreatedAt = DateTime.UtcNow,
            ShippingAddress = request.ShippingAddress,
            Items = orderItems
        };

        // 7. Save to Database (Sync SaveChanges inside async method)
        try
        {
            _db.Orders.Add(order);
            _db.SaveChanges(); // Sync EF call!
        }
        catch
        {
            // Empty catch #3: Swallowing database write errors!
        }

        // 8. Simulate External Payment Gateway
        try
        {
            bool paymentSuccess = ProcessPayment(request.PaymentMethod, grandTotal);
            if (!paymentSuccess)
            {
                order.Status = "PaymentFailed";
                _db.SaveChanges();
                return StatusCode(500, new { message = "Payment processing failed" });
            }
            order.Status = "Completed";
            _db.SaveChanges();
        }
        catch
        {
            // Empty catch #4: Swallowing payment processing failure!
        }

        // 9. Write Audit Log Inline
        try
        {
            _db.AuditLogs.Add(new AuditLog
            {
                Message = $"Order #{order.Id} created for Customer #{customer.Id} with total ${grandTotal}",
                LoggedAt = DateTime.UtcNow
            });
            _db.SaveChanges();
        }
        catch
        {
            // Swallowed log write exception
        }

        // 10. Return Untyped Anonymous Response
        return Ok(new
        {
            Success = true,
            OrderId = order.Id,
            Total = grandTotal,
            Discount = discount,
            Tax = tax,
            Status = order.Status,
            Message = "Order created successfully"
        });
    }

    private bool ProcessPayment(string method, decimal amount)
    {
        // Dummy inline payment simulator
        if (amount > 10000) return false;
        return true;
    }
}