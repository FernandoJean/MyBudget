using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Dtos
{
    public sealed record FilterDateDto
    {
        public FilterPeriodType PeriodType { get; init; }
        public DateTime? StartDate { get; init; }
        public DateTime? EndDate { get; init; }
    }
}