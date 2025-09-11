namespace MyBudget.Domain.Entities
{
    using MyBudget.Domain.Enums;

    public sealed class Expense
    {
        public Expense(DateTime date, double amount, string description, PaymentStatus paymentStatus, Guid subCategoryId, string? observation)
        {
            Id = Guid.NewGuid();
            Date = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            SubCategoryId = subCategoryId;
            Observation = observation;
        }

        public Expense(DateTime date, double amount, string description, PaymentStatus paymentStatus, Guid subCategoryId, string subCategoryName, string? observation)
        {
            Id = Guid.NewGuid();
            Date = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            SubCategoryId = subCategoryId;
            SubCategoryName = subCategoryName;
            Observation = observation;
        }

        public Expense()
        { }

        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public PaymentStatus PaymentStatus { get; set; }
        public Guid SubCategoryId { get; set; }
        public string? SubCategoryName { get; set; }
        public string? Observation { get; set; }
    }
}