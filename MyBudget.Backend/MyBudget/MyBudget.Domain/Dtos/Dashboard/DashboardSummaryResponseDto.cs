namespace MyBudget.Domain.Dtos.Dashboard
{
    public sealed record DashboardSummaryResponseDto
    {
        public decimal TotalIncomeMonth { get; set; }
        public decimal TotalExpenseMonth { get; set; }
        public decimal BalanceMonth { get; set; }
        public decimal PreviousMonthBalance { get; set; }
    }
}