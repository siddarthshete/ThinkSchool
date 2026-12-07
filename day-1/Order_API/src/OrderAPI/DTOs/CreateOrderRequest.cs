using OrderApi.Models;
namespace OrderApi.DTOs;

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