namespace MyBudget.Core.Dtos
{
    using MyBudget.Core.Enums;

    public sealed class ExpenseFilterDto
    {
        public FilterPeriodType PeriodType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
