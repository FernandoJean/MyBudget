namespace MyBudget.Domain.Dtos.Charts
{
    public sealed record BurndownChartResponseDto
    {
        public IReadOnlyCollection<DailyDataDto> DailyData { get; init; } = [];
    }
}