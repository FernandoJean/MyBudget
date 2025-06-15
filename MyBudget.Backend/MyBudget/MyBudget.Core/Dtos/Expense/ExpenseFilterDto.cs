namespace MyBudget.Core.Dtos.Expense
{
    using MyBudget.Core.Enums;

    public sealed class ExpenseFilterDto
    {
        public FilterPeriodType PeriodType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
