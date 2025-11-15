using MyBudget.Application.UseCases.Dashboards.Interfaces;
using MyBudget.Domain.Dtos.Dashboard;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Dashboards
{
    public sealed class GetDashboardSummaryUseCase(IIncomeRepository incomeRepository, IExpenseRepository expenseRepository) : IGetDashboardSummaryUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly IExpenseRepository _expenseRepository = expenseRepository;

        public async Task<DashboardSummaryResponseDto> GetDashboardSummary(CancellationToken ctx)
        {
            var today = DateTime.UtcNow;
            int currentMonth = today.Month;
            int currentYear = today.Year;

            var previousMonth = today.AddMonths(-1).Month;
            var previousYear = today.AddMonths(-1).Year;

            var incomeMonthTask = _incomeRepository.GetTotalIncomeAsync(currentYear, currentMonth, ctx);
            var expenseMonthTask = _expenseRepository.GetTotalExpenseAsync(currentYear, currentMonth, ctx);
            var incomePrevTask = _incomeRepository.GetTotalIncomeAsync(previousYear, previousMonth, ctx);
            var expensePrevTask = _expenseRepository.GetTotalExpenseAsync(previousYear, previousMonth, ctx);

            await Task.WhenAll(incomeMonthTask, expenseMonthTask, incomePrevTask, expensePrevTask);

            var incomeMonth = await incomeMonthTask;
            var expenseMonth = await expenseMonthTask;
            var incomePrev = await incomePrevTask;
            var expensePrev = await expensePrevTask;

            return new DashboardSummaryResponseDto
            {
                TotalIncomeMonth = incomeMonth,
                TotalExpenseMonth = expenseMonth,
                BalanceMonth = incomeMonth - expenseMonth,
                PreviousMonthBalance = incomePrev - expensePrev,
            };
        }
    }
}