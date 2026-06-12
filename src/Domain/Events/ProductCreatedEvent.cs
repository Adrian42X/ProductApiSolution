namespace Domain.Events
{
    public class ProductCreatedEvent
    {
        public int ProductId { get; }
        public string ProductName { get; }
        public DateTime OccurredOn { get; }

        public ProductCreatedEvent(int productId, string productName)
        {
            ProductId = productId;
            ProductName = productName;
            OccurredOn = DateTime.UtcNow;
        }
    }
}
