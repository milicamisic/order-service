using OrderService.Application.Dtos;
using OrderService.Domain;

namespace OrderService.Application
{
    public interface IOrderService
    {
        Task<OrderDto> CreateAsync(CreateOrderDto request, string? idempotencyKey);
        Task<OrderDto?> GetByIdAsync(Guid id);
        Task<List<OrderDto>> GetByUserAsync(Guid userId, int page, int pageSize);
        Task UpdateStatusAsync(Guid orderId, OrderStatus status);
    }
}
