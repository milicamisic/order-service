using OrderService.Application.Dtos;
using OrderService.Application.Exceptions;
using OrderService.Domain;
using Microsoft.Extensions.Caching.Memory;
using OrderService.Application.Mappers;

namespace OrderService.Application
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;
        private readonly IMemoryCache _cache;

        public OrderService(IOrderRepository repo, IMemoryCache cache)
        {
            _repo = repo;
            _cache = cache;
        }

        public async Task<OrderDto> CreateAsync(CreateOrderDto request, string? idempotencyKey)
        {
            if (!string.IsNullOrEmpty(idempotencyKey))
            {
                var existing = await _repo.GetByIdempotencyKeyAsync(idempotencyKey);

                if (existing != null)
                {
                    return OrderMapper.ToDto(existing);
                }
            }

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                    throw new ValidationException("Quantity must be greater than zero");
            }

            Order order = null!;

            await _repo.ExecuteInTransactionAsync(() =>
            {
                order = new Order
                {
                    Id = Guid.NewGuid(),
                    UserId = request.UserId,
                    CreatedAt = DateTime.UtcNow,
                    Status = OrderStatus.Created,
                    Items = request.Items.Select(i => new OrderItem
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity
                    }).ToList()
                };

                _repo.Add(order);

                if (!string.IsNullOrEmpty(idempotencyKey))
                {
                    _repo.SaveIdempotencyKey(idempotencyKey, order.Id);
                }

                return Task.CompletedTask;
            });

            return OrderMapper.ToDto(order);
        }

        public async Task<OrderDto?> GetByIdAsync(Guid id)
        {
            string cacheKey = $"order:{id}";

            if (_cache.TryGetValue(cacheKey, out OrderDto? cachedOrder))
            {
                return cachedOrder;
            }

            var order = await _repo.GetByIdAsync(id);
            if (order == null)
                throw new NotFoundException("Order not found");

            var result = OrderMapper.ToDto(order);

            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

            return result;
        }

        public async Task<List<OrderDto>> GetByUserAsync(Guid userId, int page, int pageSize)
        {
            var orders = await _repo.GetByUserIdAsync(userId, page, pageSize);

            return orders.Select(order => OrderMapper.ToDto(order)).ToList();
        }


        public async Task UpdateStatusAsync(Guid orderId, OrderStatus newStatus)
        {
            var order = await _repo.GetByIdAsync(orderId);

            if (order == null)
                throw new NotFoundException("Order not found");

            order.ChangeStatus(newStatus);

            await _repo.Update(order);
            await _repo.SaveChangesAsync();

            _cache.Remove($"order:{orderId}");
        }
    }
}
