using Microsoft.EntityFrameworkCore;
using OrderService.Application;
using OrderService.Domain;
using OrderService.Infrastructure.Data;

namespace OrderService.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;

        public OrderRepository(AppDbContext db)
        {
            _db = db;
        }

        public void Add(Order order)
        {
            _db.Orders.Add(order);
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetByUserIdAsync(Guid userId, int page, int pageSize)
        {
            return await _db.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public Task Update(Order order)
        {
            _db.Orders.Update(order);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }

        public async Task ExecuteInTransactionAsync(Func<Task> action)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                await action();
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Order?> GetByIdempotencyKeyAsync(string key)
        {
            return await _db.IdempotencyKeys
                .Where(x => x.Key == key)
                .Join(_db.Orders,
                    ik => ik.OrderId,
                    o => o.Id,
                    (ik, o) => o)
                .Include(o => o.Items)
                .FirstOrDefaultAsync();
        }

        public void SaveIdempotencyKey(string key, Guid orderId)
        {
            _db.IdempotencyKeys.Add(new IdempotencyKey
            {
                Key = key,
                OrderId = orderId
            });
        }
    }
}
