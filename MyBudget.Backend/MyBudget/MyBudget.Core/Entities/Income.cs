namespace MyBudget.Core.Entities
{
    public sealed class Income
    {
        public Income(DateTime date, double amount)
        {
            Id = Guid.NewGuid();
            Date = date;
            Amount = amount;
        }

        public Income(Guid id, DateTime date, double amount)
        {
            Id = id;
            Date = date;
            Amount = amount;
        }

        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public double Amount { get; set; }
    }
}
