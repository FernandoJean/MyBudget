namespace MyBudget.Core.Entities
{
    public sealed class Expense
    {
        public Expense(DateTime date, double amount, string description)
        {
            Id = Guid.NewGuid();
            Date = date;
            Amount = amount;
            Description = description;
            CreatedAt = DateTime.UtcNow;
        }

        public Guid Id { get; set; }  
        public DateTime Date { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
