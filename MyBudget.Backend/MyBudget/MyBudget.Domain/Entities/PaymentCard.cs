namespace MyBudget.Domain.Entities
{
    public sealed class PaymentCard
    {
        public PaymentCard()
        { }

        public PaymentCard(Guid userId, string name, string color)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Name = name;
            Color = color;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string Name { get; private set; }
        public string Color { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
    }
}