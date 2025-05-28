namespace MyBudget.Core.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Enums;
    using MyBudget.Core.Helpers;
    using MyBudget.Core.Interfaces.Repositories;
    using MyBudget.Core.Interfaces.Services;
    using MyBudget.Core.Interfaces.UseCases;
    using System.Threading;

    public sealed class ExpenseUseCase : IExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ICacheService _cacheService;

        public ExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService)
        {
            _expenseRepository = expenseRepository;
            _cacheService = cacheService;
        }

        public async Task<Expense> Post(CreateExpenseDto createExpenseDto, CancellationToken ctx)
        {
            var expense = new Expense(createExpenseDto.Date, createExpenseDto.Amount, createExpenseDto.Description, createExpenseDto.PaymentStatus, createExpenseDto.SubCategoryId);

            await _expenseRepository.InsertExpense(expense, ctx);

            _cacheService.Remove(CacheKeys.Expense);

            return expense;
        }

        public async Task<IEnumerable<ExpenseDto>> GetAll(ExpenseFilterDto expenseFilterDto, CancellationToken ctx)
        {
            DateTime? startDate = null;
            DateTime? endDate = null;

            switch (expenseFilterDto.PeriodType)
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
                    startDate = expenseFilterDto.StartDate;
                    endDate = expenseFilterDto.EndDate;
                    break;
                case FilterPeriodType.All:
                default:
                    break;
            }

            string filterPart = $"start-{startDate?.ToString("yyyyMMdd") ?? "null"}_end-{endDate?.ToString("yyyyMMdd") ?? "null"}";

            var cacheKey = string.Format(CacheKeys.ExpenseKey, filterPart);

            var cachedExpenses = _cacheService.Get<IEnumerable<ExpenseDto>>(cacheKey);

            if (cachedExpenses != null)
            {
                return cachedExpenses;
            }

            var expenses = await _expenseRepository.GetAllExpenses(startDate, endDate, ctx);

            var expensesDto = expenses.Select(expense => new ExpenseDto
            {
                Id = expense.Id,
                Date = expense.Date,
                Amount = expense.Amount,
                Description = expense.Description,
                PaymentStatus = expense.PaymentStatus,
                SubCategoryId = expense.SubCategoryId
            });

            _cacheService.Set(cacheKey, expensesDto);

            return expensesDto;
        }
    }
}
