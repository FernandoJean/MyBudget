using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Dtos
{
    public sealed class FilterDateDto
    {
        public FilterPeriodType PeriodType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
