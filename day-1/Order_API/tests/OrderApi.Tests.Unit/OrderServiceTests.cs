using Xunit;
using Moq;
using OrderApi.Discounts;
using OrderApi.DTOs;
using OrderApi.Interfaces;
using OrderApi.Models;
using OrderApi.Services;

namespace OrderApi.Tests.Unit;

public class OrderServiceTests
{
    [Fact]
    public async Task CreateOrderAsync_WithValidRequest_ReturnsCompletedOrder()
    {
        // Arrange
        var customerRepo = new Mock<ICustomerRepository>();
        var productRepo = new Mock<IProductRepository>();
        var couponRepo = new Mock<ICouponRepository>();
        var orderRepo = new Mock<IOrderRepository>();
        var taxCalc = new Mock<ITaxCalculator>();
        var payment = new Mock<IPaymentProcessor>();

        customerRepo.Setup(r => r.GetCustomerByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Customer { Id = 1, Name = "Alice", IsVip = false });
        productRepo.Setup(r => r.GetProductsByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product> { new Product { Id = 101, Name = "Widget", Price = 10, StockQuantity = 100 } });
        productRepo.Setup(r => r.HasSufficientStockAsync(101, 2, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        productRepo.Setup(r => r.ReserveStockAsync(101, 2, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        taxCalc.Setup(t => t.CalculateTax(20, null)).Returns(1.0m);
        payment.Setup(p => p.ProcessPaymentAsync("CreditCard", 21, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        orderRepo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var service = new OrderService(
            customerRepo.Object, productRepo.Object, couponRepo.Object, orderRepo.Object,
            new DiscountService(new DiscountEngine(new IDiscountRule[] {
                new VipDiscountRule(),
                new BulkOrderDiscountRule(),
                new CouponDiscountRule(couponRepo.Object)
            })), taxCalc.Object, payment.Object);

        var request = new CreateOrderRequest
        {
            CustomerId = 1,
            Items = new List<OrderItemRequest> { new OrderItemRequest { ProductId = 101, Quantity = 2 } },
            PaymentMethod = "CreditCard"
        };

        // Act
        var result = await service.CreateOrderAsync(request, CancellationToken.None);

        // Assert
        Assert.Equal("Completed", result.Status);
        Assert.Equal(21, result.Total);
    }

    [Fact]
public async Task CreateOrderAsync_WithMissingCustomer_ThrowsKeyNotFoundException()
{
    // Arrange
    var customerRepo = new Mock<ICustomerRepository>();
    customerRepo.Setup(r => r.GetCustomerByIdAsync(999, It.IsAny<CancellationToken>()))
        .ReturnsAsync((Customer?)null);

    var service = new OrderService(
        customerRepo.Object,
        new Mock<IProductRepository>().Object,
        new Mock<ICouponRepository>().Object,
        new Mock<IOrderRepository>().Object,
        new DiscountService(new DiscountEngine(new IDiscountRule[] {
            new VipDiscountRule(),
            new BulkOrderDiscountRule(),
            new CouponDiscountRule(new Mock<ICouponRepository>().Object)
        })),
        new Mock<ITaxCalculator>().Object,
        new Mock<IPaymentProcessor>().Object);

    var request = new CreateOrderRequest
    {
        CustomerId = 999,
        Items = new List<OrderItemRequest> { new OrderItemRequest { ProductId = 101, Quantity = 1 } },
        PaymentMethod = "CreditCard"
    };

    // Act & Assert
    await Assert.ThrowsAsync<KeyNotFoundException>(() => service.CreateOrderAsync(request, CancellationToken.None));
}

    // Test: validation rejects orders with negative quantity
    [Fact]
    public async Task CreateOrderAsync_WithNegativeQuantity_ThrowsArgumentException()
    {
        var customerRepo = new Mock<ICustomerRepository>();
        customerRepo.Setup(r => r.GetCustomerByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Customer { Id = 1, Name = "Alice", IsVip = false });

        var productRepo = new Mock<IProductRepository>();
        productRepo.Setup(r => r.GetProductsByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product> { new Product { Id = 101, Name = "Widget", Price = 10, StockQuantity = 100 } });

        var service = new OrderService(
            customerRepo.Object, productRepo.Object,
            new Mock<ICouponRepository>().Object,
            new Mock<IOrderRepository>().Object,
            new DiscountService(new DiscountEngine(new IDiscountRule[] {
                new VipDiscountRule(), new BulkOrderDiscountRule(),
                new CouponDiscountRule(new Mock<ICouponRepository>().Object)
            })),
            new Mock<ITaxCalculator>().Object,
            new Mock<IPaymentProcessor>().Object);

        var request = new CreateOrderRequest
        {
            CustomerId = 1,
            Items = new List<OrderItemRequest> { new OrderItemRequest { ProductId = 101, Quantity = -3 } },
            PaymentMethod = "CreditCard"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateOrderAsync(request, CancellationToken.None));
    }

    // Test: validation rejects orders with zero quantity
    [Fact]
    public async Task CreateOrderAsync_WithZeroQuantity_ThrowsArgumentException()
    {
        var customerRepo = new Mock<ICustomerRepository>();
        customerRepo.Setup(r => r.GetCustomerByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Customer { Id = 1, Name = "Alice", IsVip = false });

        var productRepo = new Mock<IProductRepository>();
        productRepo.Setup(r => r.GetProductsByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product> { new Product { Id = 101, Name = "Widget", Price = 10, StockQuantity = 100 } });

        var service = new OrderService(
            customerRepo.Object, productRepo.Object,
            new Mock<ICouponRepository>().Object,
            new Mock<IOrderRepository>().Object,
            new DiscountService(new DiscountEngine(new IDiscountRule[] {
                new VipDiscountRule(), new BulkOrderDiscountRule(),
                new CouponDiscountRule(new Mock<ICouponRepository>().Object)
            })),
            new Mock<ITaxCalculator>().Object,
            new Mock<IPaymentProcessor>().Object);

        var request = new CreateOrderRequest
        {
            CustomerId = 1,
            Items = new List<OrderItemRequest> { new OrderItemRequest { ProductId = 101, Quantity = 0 } },
            PaymentMethod = "CreditCard"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateOrderAsync(request, CancellationToken.None));
    }

    // Test: validation rejects orders with empty items
    [Fact]
    public async Task CreateOrderAsync_WithEmptyItems_ThrowsArgumentException()
    {
        var service = new OrderService(
            new Mock<ICustomerRepository>().Object,
            new Mock<IProductRepository>().Object,
            new Mock<ICouponRepository>().Object,
            new Mock<IOrderRepository>().Object,
            new DiscountService(new DiscountEngine(new IDiscountRule[] {
                new VipDiscountRule(), new BulkOrderDiscountRule(),
                new CouponDiscountRule(new Mock<ICouponRepository>().Object)
            })),
            new Mock<ITaxCalculator>().Object,
            new Mock<IPaymentProcessor>().Object);

        var request = new CreateOrderRequest
        {
            CustomerId = 1,
            Items = new List<OrderItemRequest>(),
            PaymentMethod = "CreditCard"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateOrderAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task CreateOrderAsync_WithInsufficientStock_ThrowsInvalidOperationException()
    {
        // Arrange
        var customerRepo = new Mock<ICustomerRepository>();
        customerRepo.Setup(r => r.GetCustomerByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Customer { Id = 1, Name = "Alice", IsVip = false });

        var productRepo = new Mock<IProductRepository>();
        productRepo.Setup(r => r.GetProductsByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product> { new Product { Id = 101, Name = "Widget", Price = 10, StockQuantity = 1 } });

        var service = new OrderService(
            customerRepo.Object, productRepo.Object,
            new Mock<ICouponRepository>().Object,
            new Mock<IOrderRepository>().Object,
            new DiscountService(new DiscountEngine(new IDiscountRule[] {
                new VipDiscountRule(),
                new BulkOrderDiscountRule(),
                new CouponDiscountRule(new Mock<ICouponRepository>().Object)
            })),
            new Mock<ITaxCalculator>().Object,
            new Mock<IPaymentProcessor>().Object);

        var request = new CreateOrderRequest
        {
            CustomerId = 1,
            Items = new List<OrderItemRequest> { new OrderItemRequest { ProductId = 101, Quantity = 5 } },
            PaymentMethod = "CreditCard"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateOrderAsync(request, CancellationToken.None));
    }
}