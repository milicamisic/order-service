using OrderService.Domain;

namespace OrderService.Application.Dtos
{
    public class UpdateOrderStatusDto
    {
        public OrderStatus Status { get; set; }
    }
}
