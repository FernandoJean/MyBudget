using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Entities
{
    public sealed class CashFlow
    {
        public CashFlow()
        { }

        public CashFlow(Guid userId, Guid referenceId, FlowType flowType, DateTime date, decimal amount, decimal balanceAfter)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            ReferenceId = referenceId;
            FlowType = flowType;
            TransactionDate = date;
            Amount = amount;
            BalanceAfter = balanceAfter;
        }

        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public Guid ReferenceId { get; private set; }
        public FlowType FlowType { get; private set; }
        public DateTime TransactionDate { get; private set; }
        public decimal Amount { get; private set; }
        public decimal BalanceAfter { get; private set; }

        public void SetAmount(decimal amount) => Amount = amount;

        public void SetDate(DateTime date) => TransactionDate = date;

        public void SetBalanceAfter(decimal newBalance) => BalanceAfter += newBalance;
    }
}