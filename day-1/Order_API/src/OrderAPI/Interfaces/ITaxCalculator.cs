using OrderApi.Models;
namespace OrderApi.Interfaces;

public interface ITaxCalculator
{
    decimal CalculateTax(decimal taxableAmount, Address? shippingAddress);
}