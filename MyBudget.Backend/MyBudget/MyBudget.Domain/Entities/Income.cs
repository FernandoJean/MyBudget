namespace MyBudget.Domain.Entities
{
    public sealed class Income
    {
        public Income()
        { }

        public Income(DateTime date, string description, decimal amount)
        {
            Id = Guid.NewGuid();
            Date = date;
            Description = description;
            Amount = amount;
        }

        public Income(Guid id, DateTime date, string description, decimal amount)
        {
            Id = id;
            Date = date;
            Description = description;
            Amount = amount;
        }

        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}