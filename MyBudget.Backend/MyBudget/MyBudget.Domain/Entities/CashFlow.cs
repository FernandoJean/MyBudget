using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Entities
{
    public sealed class CashFlow
    {
        public CashFlow()
        { }

        public CashFlow(Guid referenceId, FlowType flowType, DateTime date, decimal amount, decimal balanceAfter)
        {
            Id = Guid.NewGuid();
            ReferenceId = referenceId;
            FlowType = flowType;
            Date = date;
            Amount = amount;
            BalanceAfter = balanceAfter;
        }

        public Guid Id { get; private set; }
        public Guid ReferenceId { get; private set; }
        public FlowType FlowType { get; private set; }
        public DateTime Date { get; private set; }
        public decimal Amount { get; private set; }
        public decimal BalanceAfter { get; private set; }

        public void SetAmount(decimal amount) => Amount = amount;

        public void SetDate(DateTime date) => Date = date;

        public void SetBalanceAfter(decimal newBalance) => BalanceAfter += newBalance;
    }
}