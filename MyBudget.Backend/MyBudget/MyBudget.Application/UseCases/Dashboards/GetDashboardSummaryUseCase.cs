using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Dashboards.Interfaces;
using MyBudget.Domain.Dtos.Dashboard;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Dashboards
{
    public sealed class GetDashboardSummaryUseCase(IIncomeRepository incomeRepository, IExpenseRepository expenseRepository, ICurrentUserService currentUserService) : IGetDashboardSummaryUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<DashboardSummaryResponseDto> GetDashboardSummary(CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var today = DateTime.UtcNow;
            int currentMonth = today.Month;
            int currentYear = today.Year;

            var previous = today.AddMonths(-1);
            int previousMonth = previous.Month;
            int previousYear = previous.Year;

            var incomeMonthTask = _incomeRepository.GetTotalIncomeAsync(userId, currentYear, currentMonth, ctx);
            var expenseMonthTask = _expenseRepository.GetTotalExpenseAsync(userId, currentYear, currentMonth, ctx);
            var incomePrevTask = _incomeRepository.GetTotalIncomeAsync(userId, previousYear, previousMonth, ctx);
            var expensePrevTask = _expenseRepository.GetTotalExpenseAsync(userId, previousYear, previousMonth, ctx);

            await Task.WhenAll(incomeMonthTask, expenseMonthTask, incomePrevTask, expensePrevTask);

            var incomeMonth = incomeMonthTask.Result;
            var expenseMonth = expenseMonthTask.Result;
            var incomePrev = incomePrevTask.Result;
            var expensePrev = expensePrevTask.Result;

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