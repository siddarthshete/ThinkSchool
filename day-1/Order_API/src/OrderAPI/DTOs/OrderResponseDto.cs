namespace OrderApi.DTOs;

public class OrderResponseDto
{
    public int OrderId { get; set; }
    public decimal Total { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public string Status { get; set; } = "";
    public string Message { get; set; } = "";
}

public class OrderItemResponseDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}