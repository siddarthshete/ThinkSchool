using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using OrderApi.DTOs;
using OrderApi.Data;
using Xunit;

namespace OrderApi.Tests.Integration;

public class OrderApiIntegrationTests : IClassFixture<WebApplicationFactory<OrderDbContext>>
{
    private readonly WebApplicationFactory<OrderDbContext> _factory;

    public OrderApiIntegrationTests(WebApplicationFactory<OrderDbContext> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_CreateOrder_ReturnsCreatedOrder()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new CreateOrderRequest
        {
            CustomerId = 1,
            Items = new List<OrderItemRequest> { new OrderItemRequest { ProductId = 101, Quantity = 2 } },
            PaymentMethod = "CreditCard"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/orders", request);

        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<OrderResponseDto>();
        Assert.NotNull(result);
        Assert.Equal("Completed", result.Status);
        Assert.True(result.OrderId > 0);
    }
}