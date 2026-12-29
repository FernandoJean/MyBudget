using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Entities
{
    public sealed class InstallmentPurchase
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public Guid SubCategoryId { get; private set; }
        public Guid? PaymentCardId { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public decimal TotalAmount { get; private set; }
        public decimal InstallmentAmount { get; private set; }
        public int InstallmentCount { get; private set; }
        public int InitialInstallment { get; private set; }
        public DateTime FirstDueDate { get; private set; }
        public string? Observation { get; private set; }

        private InstallmentPurchase()
        { }

        public InstallmentPurchase(Guid userId, Guid subCategoryId, Guid? paymentCardId, PaymentMethod paymentMethod, string title, decimal totalAmount, decimal? installmentAmount, int installmentCount, int initialInstallment, DateTime firstDueDate, string? observation)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            SubCategoryId = subCategoryId;
            PaymentCardId = paymentCardId;
            PaymentMethod = paymentMethod;
            Title = title.Trim();
            InstallmentCount = installmentCount;
            InitialInstallment = initialInstallment;
            FirstDueDate = firstDueDate.Date;
            Observation = string.IsNullOrWhiteSpace(observation) ? null : observation.Trim();

            if (installmentAmount.HasValue)
            {
                InstallmentAmount = decimal.Round(installmentAmount.Value, 2);
                TotalAmount = InstallmentAmount * installmentCount;
            }
            else
            {
                TotalAmount = decimal.Round(totalAmount, 2);
                InstallmentAmount = Math.Floor(TotalAmount / installmentCount * 100) / 100;
            }
        }

        public IReadOnlyList<Expense> GenerateInstallments()
        {
            var expenses = new List<Expense>();

            for (var number = InitialInstallment; number <= InstallmentCount; number++)
            {
                var amount = number == InstallmentCount
                    ? TotalAmount - InstallmentAmount * (InstallmentCount - 1)
                    : InstallmentAmount;

                var dueDate = FirstDueDate.AddMonths(number - 1);

                expenses.Add(new Expense(UserId, dueDate, amount, $"{Title} ({number}/{InstallmentCount})", PaymentStatus.Unpaid, PaymentMethod, SubCategoryId, Observation, dueDate, PaymentCardId)
                {
                    InstallmentPurchaseId = Id,
                    InstallmentNumber = number
                });
            }

            return expenses;
        }
    }
}