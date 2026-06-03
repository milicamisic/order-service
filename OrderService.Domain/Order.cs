using OrderService.Domain.Exceptions;

namespace OrderService.Domain
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid UserId { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Created;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<OrderItem> Items { get; set; } = [];
        public void ChangeStatus(OrderStatus newStatus)
        {
            if (!IsValidTransition(Status, newStatus))
                throw new InvalidOrderStatusTransitionException(Status, newStatus);

            Status = newStatus;
        }

        private bool IsValidTransition(OrderStatus current, OrderStatus next)
        {
            return current switch
            {
                OrderStatus.Created => next is OrderStatus.Shipped or OrderStatus.Cancelled,
                OrderStatus.Shipped => next is OrderStatus.Delivered,
                _ => false
            };
        }
    }
}
