namespace MyBudget.Domain.Dtos.Charts
{
    public sealed record BurndownChartResponseDto
    {
        public List<DailyDataDto> TransactionDate { get; set; } = [];
    }
}