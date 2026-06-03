using OrderService.Domain;

namespace OrderService.Application
{
    public interface IOrderRepository
    {
        void Add(Order order);
        Task<Order?> GetByIdAsync(Guid id);
        Task<List<Order>> GetByUserIdAsync(Guid userId, int page, int pageSize);
        Task Update(Order order);
        Task SaveChangesAsync();
        Task ExecuteInTransactionAsync(Func<Task> action);
        Task<Order?> GetByIdempotencyKeyAsync(string key);
        void SaveIdempotencyKey(string key, Guid orderId);
    }
}
