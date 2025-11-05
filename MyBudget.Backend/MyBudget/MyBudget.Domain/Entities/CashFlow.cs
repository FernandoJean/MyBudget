using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Entities
{
    public sealed class CashFlow
    {
        public CashFlow(Guid referenceId, FlowType flowType, DateTime date, double amount, double balanceAfter)
        {
            Id = Guid.NewGuid();
            ReferenceId = referenceId;
            FlowType = flowType;
            Date = date;
            Amount = amount;
            BalanceAfter = balanceAfter;
        }

        public CashFlow() { }

        public Guid Id { get; private set; }
        public Guid ReferenceId { get; private set; }
        public FlowType FlowType { get; private set; }
        public DateTime Date { get; private set; }
        public double Amount { get; private set; }
        public double BalanceAfter { get; private set; }

        public void SetAmount(double amount) => Amount = amount;
        public void SetDate(DateTime date) => Date = date;
        public void SetBalanceAfter(double newBalance) => BalanceAfter += newBalance;
    }
}
