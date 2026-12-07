using OrderApi.DTOs;

namespace OrderApi.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
}