using OrderApi.DTOs;
using OrderApi.Interfaces;
using OrderApi.Models;

namespace OrderApi.Services;

public class OrderService : IOrderService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICouponRepository _couponRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IDiscountService _discountService;
    private readonly ITaxCalculator _taxCalculator;
    private readonly IPaymentProcessor _paymentProcessor;

    public OrderService(
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        ICouponRepository couponRepository,
        IOrderRepository orderRepository,
        IDiscountService discountService,
        ITaxCalculator taxCalculator,
        IPaymentProcessor paymentProcessor)
    {
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _couponRepository = couponRepository;
        _orderRepository = orderRepository;
        _discountService = discountService;
        _taxCalculator = taxCalculator;
        _paymentProcessor = paymentProcessor;
    }

    public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        if (request.Items == null || request.Items.Count == 0)
        {
            throw new ArgumentException("At least one order item is required.");
        }

        var customer = await _customerRepository.GetCustomerByIdAsync(request.CustomerId, ct)
            ?? throw new KeyNotFoundException("Customer not found.");

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _productRepository.GetProductsByIdsAsync(productIds, ct);
        var productLookup = products.ToDictionary(p => p.Id);

        decimal subtotal = 0;
        var orderItems = new List<OrderItem>();

        foreach (var itemReq in request.Items)
        {
            if (itemReq.Quantity <= 0)
            {
                throw new ArgumentException($"Invalid quantity for product {itemReq.ProductId}.");
            }

            if (!productLookup.TryGetValue(itemReq.ProductId, out var product))
            {
                throw new KeyNotFoundException($"Product {itemReq.ProductId} not found.");
            }

            if (product.StockQuantity < itemReq.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}.");
            }

            // Reserve stock
            await _productRepository.ReserveStockAsync(product.Id, itemReq.Quantity, ct);

            decimal itemTotal = product.Price * itemReq.Quantity;
            subtotal += itemTotal;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = itemReq.Quantity,
                UnitPrice = product.Price
            });
        }

        decimal discount = await _discountService.CalculateDiscountAsync(subtotal, customer, request.CouponCode, ct);
        decimal taxableAmount = Math.Max(0, subtotal - discount);

        decimal tax = _taxCalculator.CalculateTax(taxableAmount, request.ShippingAddress);

        decimal grandTotal = taxableAmount + tax;

        bool paymentSuccess = await _paymentProcessor.ProcessPaymentAsync(
            request.PaymentMethod, grandTotal, ct);

        if (!paymentSuccess)
        {
            throw new InvalidOperationException("Payment processing failed.");
        }

        var order = new Order
        {
            CustomerId = customer.Id,
            TotalAmount = grandTotal,
            DiscountAmount = discount,
            TaxAmount = tax,
            Status = "Completed",
            CreatedAt = DateTime.UtcNow,
            ShippingAddress = request.ShippingAddress,
            Items = orderItems
        };

        await _orderRepository.AddOrderAsync(order, ct);
        await _orderRepository.SaveChangesAsync(ct);

        return new OrderResponseDto
        {
            OrderId = order.Id,
            Total = grandTotal,
            Discount = discount,
            Tax = tax,
            Status = order.Status,
            Message = "Order created successfully."
        };
    }
}