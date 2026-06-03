namespace OrderService.Domain
{
    public class IdempotencyKey
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Key { get; set; } = null!;

        public Guid OrderId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}