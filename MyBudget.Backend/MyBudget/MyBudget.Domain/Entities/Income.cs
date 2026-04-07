namespace MyBudget.Domain.Entities
{
    public sealed class Income
    {
        public Income()
        { }

        public Income(Guid userId, DateTime date, string description, decimal amount)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            TransactionDate = date;
            Description = description;
            Amount = amount;
        }

        public Income(Guid id, Guid userId, DateTime date, string description, decimal amount)
        {
            Id = id;
            UserId = userId;
            TransactionDate = date;
            Description = description;
            Amount = amount;
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}