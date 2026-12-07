namespace OrderApi.Models;

public class Coupon
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public decimal DiscountPercentage { get; set; }
    public bool IsActive { get; set; }
}