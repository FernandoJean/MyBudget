namespace MyBudget.Domain.Entities
{
    using MyBudget.Domain.Enums;

    public sealed class Expense
    {
        public Expense()
        { }

        public Expense(Guid userId, DateTime date, decimal amount, string description, PaymentStatus paymentStatus, Guid subcategoryId, string? observation, DateTime? dueDate, Guid? recurringExpenseId = null)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            TransactionDate = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            SubcategoryId = subcategoryId;
            Observation = observation;
            DueDate = dueDate;
            RecurringExpenseId = recurringExpenseId;
        }

        public Expense(Guid userId, DateTime date, decimal amount, string description, PaymentStatus paymentStatus, Guid subcategoryId, string subcategoryName, string? observation, DateTime? dueDate, Guid? recurringExpenseId = null)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            TransactionDate = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            SubcategoryId = subcategoryId;
            SubcategoryName = subcategoryName;
            Observation = observation;
            DueDate = dueDate;
            RecurringExpenseId = recurringExpenseId;
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? RecurringExpenseId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public PaymentStatus PaymentStatus { get; set; }
        public Guid SubcategoryId { get; set; }
        public string? SubcategoryName { get; set; }
        public string? Observation { get; set; }
        public DateTime? DueDate { get; set; }
        public RecurringExpense? RecurringExpense { get; set; }
    }
}