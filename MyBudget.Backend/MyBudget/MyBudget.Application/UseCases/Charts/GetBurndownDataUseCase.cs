using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Charts.Interfaces;
using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Charts
{
    public sealed class GetBurndownDataUseCase(
        IIncomeRepository incomeRepository,
        IExpenseRepository expenseRepository,
        ICurrentUserService currentUserService) : IGetBurndownDataUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<BurndownChartResponseDto> GetBurndownData(DateTime startDate, DateTime endDate, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var incomes = await _incomeRepository.GetByDateRangeAsync(userId, startDate, endDate, ctx);
            var expenses = await _expenseRepository.GetByDateRangeAsync(userId, startDate, endDate, ctx);

            var dailyData = new List<DailyDataDto>();
            decimal salaryRemaining = 0;
            decimal accumulatedPaid = 0;
            decimal accumulatedUnpaid = 0;

            for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                var dailyIncome = incomes
                    .Where(inc => inc.TransactionDate.Date == date.Date)
                    .Sum(inc => inc.Amount);

                salaryRemaining += dailyIncome;

                var dailyPaidExpenses = expenses
                    .Where(exp => exp.TransactionDate.Date == date.Date && exp.PaymentStatus == PaymentStatus.Paid)
                    .Sum(exp => exp.Amount);

                accumulatedPaid += dailyPaidExpenses;
                salaryRemaining -= dailyPaidExpenses;

                var dailyUnpaidExpenses = expenses
                    .Where(exp => exp.TransactionDate.Date == date.Date && exp.PaymentStatus == PaymentStatus.Unpaid)
                    .Sum(exp => exp.Amount);

                accumulatedUnpaid += dailyUnpaidExpenses;

                dailyData.Add(new DailyDataDto
                {
                    TransactionDate = date.ToString("dd/MM"),
                    Salary = salaryRemaining,
                    Cost = accumulatedPaid,
                    UnpaidCost = accumulatedUnpaid,
                    IsToday = date.Date == DateTime.Today
                });
            }

            return new BurndownChartResponseDto { DailyData = dailyData };
        }
    }
}