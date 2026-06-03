namespace OrderService.Domain.Exceptions
{
    public class InvalidOrderStatusTransitionException : Exception
    {
        public InvalidOrderStatusTransitionException(OrderStatus from, OrderStatus to)
            : base($"Invalid status transition from {from} to {to}")
        {
        }
    }
}
