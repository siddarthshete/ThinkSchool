using OrderApi.Models;
using OrderApi.Interfaces;

namespace OrderApi.Services;

public class TaxCalculator : ITaxCalculator
{
    public decimal CalculateTax(decimal taxableAmount, Address? shippingAddress)
    {
        bool isCalifornia = shippingAddress?.ZipCode?.StartsWith("90") == true || shippingAddress?.ZipCode?.StartsWith("91") == true;

        return isCalifornia
            ? taxableAmount * 0.095m
            : taxableAmount * 0.05m;
    }
}