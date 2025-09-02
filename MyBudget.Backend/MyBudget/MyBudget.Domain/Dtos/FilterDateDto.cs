namespace MyBudget.Domain.Dtos
{
    using MyBudget.Domain.Enums;

    public sealed class FilterDateDto
    {
        public FilterPeriodType PeriodType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
