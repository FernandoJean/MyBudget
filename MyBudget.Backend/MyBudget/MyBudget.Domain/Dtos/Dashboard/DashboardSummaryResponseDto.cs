namespace MyBudget.Domain.Dtos.Dashboard
{
    public sealed record DashboardSummaryResponseDto
    {
        public decimal TotalIncomeMonth { get; init; }
        public decimal TotalExpenseMonth { get; init; }
        public decimal BalanceMonth { get; init; }
        public decimal PreviousMonthBalance { get; init; }
    }
}