namespace MyBudget.Domain.Helpers
{
    using MyBudget.Domain.Dtos;
    using MyBudget.Domain.Enums;

    public static class DateFilterHelper
    {
        public static (DateTime? StartDate, DateTime? EndDate) BuildDateRange(FilterDateDto filterDateDto)
        {
            DateTime? startDate = null;
            DateTime? endDate = null;

            switch (filterDateDto.PeriodType)
            {
                case FilterPeriodType.Last7Days:
                    startDate = DateTime.UtcNow.AddDays(-7);
                    endDate = DateTime.UtcNow;
                    break;

                case FilterPeriodType.Last30Days:
                    startDate = DateTime.UtcNow.AddDays(-30);
                    endDate = DateTime.UtcNow;
                    break;

                case FilterPeriodType.Last3Months:
                    startDate = DateTime.UtcNow.AddMonths(-3);
                    endDate = DateTime.UtcNow;
                    break;

                case FilterPeriodType.Interval:
                    startDate = filterDateDto.StartDate;
                    endDate = filterDateDto.EndDate;
                    break;

                case FilterPeriodType.All:
                default:
                    break;
            }

            return (startDate, endDate);
        }
    }
}
