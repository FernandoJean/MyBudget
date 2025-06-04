namespace MyBudget.Core.Entities
{
    using MyBudget.Core.Enums;

    public sealed class Expense
    {
        public Expense(DateTime date, double amount, string description, PaymentStatus paymentStatus, Guid subCategoryId)
        {
            Id = Guid.NewGuid();
            Date = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            SubCategoryId = subCategoryId;
        }

        public Expense(DateTime date, double amount, string description, PaymentStatus paymentStatus, Guid subCategoryId, string subCategoryName)
        {
            Id = Guid.NewGuid();
            Date = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            SubCategoryId = subCategoryId;
            SubCategoryName = subCategoryName;
        }

        public Expense() { }

        public Guid Id { get; set; }  
        public DateTime Date { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public Guid SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
    }
}
