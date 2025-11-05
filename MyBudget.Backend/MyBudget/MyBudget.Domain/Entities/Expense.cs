namespace MyBudget.Domain.Entities
{
    using MyBudget.Domain.Enums;

    public sealed class Expense
    {
        public Expense(DateTime date, decimal amount, string description, PaymentStatus paymentStatus, Guid subcategoryId, string? observation)
        {
            Id = Guid.NewGuid();
            Date = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            SubcategoryId = subcategoryId;
            Observation = observation;
        }

        public Expense(DateTime date, decimal amount, string description, PaymentStatus paymentStatus, Guid subcategoryId, string subcategoryName, string? observation)
        {
            Id = Guid.NewGuid();
            Date = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            SubcategoryId = subcategoryId;
            SubcategoryName = subcategoryName;
            Observation = observation;
        }

        public Expense()
        { }

        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public PaymentStatus PaymentStatus { get; set; }
        public Guid SubcategoryId { get; set; }
        public string? SubcategoryName { get; set; }
        public string? Observation { get; set; }
    }
}