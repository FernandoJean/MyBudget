using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Entities
{
    public sealed class Expense
    {
        public Expense()
        { }

        public Expense(Guid userId, DateTime date, decimal amount, string description, PaymentStatus paymentStatus, PaymentMethod paymentMethod, Guid subcategoryId, string? observation, DateTime? dueDate, Guid? paymentCardId = null, Guid? recurringExpenseId = null)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            TransactionDate = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            PaymentMethod = paymentMethod;
            SubcategoryId = subcategoryId;
            Observation = observation;
            DueDate = dueDate;
            PaymentCardId = paymentCardId;
            RecurringExpenseId = recurringExpenseId;
        }

        public Expense(Guid userId, DateTime date, decimal amount, string description, PaymentStatus paymentStatus, PaymentMethod paymentMethod, Guid subcategoryId, string subcategoryName, string? observation, DateTime? dueDate, Guid? paymentCardId = null, Guid? recurringExpenseId = null)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            TransactionDate = date;
            Amount = amount;
            Description = description;
            PaymentStatus = paymentStatus;
            PaymentMethod = paymentMethod;
            SubcategoryId = subcategoryId;
            SubcategoryName = subcategoryName;
            Observation = observation;
            DueDate = dueDate;
            PaymentCardId = paymentCardId;
            RecurringExpenseId = recurringExpenseId;
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? RecurringExpenseId { get; set; }
        public Guid? PaymentCardId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public PaymentStatus PaymentStatus { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public Guid SubcategoryId { get; set; }
        public string? SubcategoryName { get; set; }
        public string? Observation { get; set; }
        public DateTime? DueDate { get; set; }
        public RecurringExpense? RecurringExpense { get; set; }
        public Guid? InstallmentPurchaseId { get; set; }
        public int? InstallmentNumber { get; set; }
    }
}