namespace MyBudget.Core.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Dtos.Expense;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Enums;
    using MyBudget.Core.Exceptions.Expense;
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

        public async Task<CreateExpenseResponseDto> Post(CreateExpenseRequestDto createExpenseDto, CancellationToken ctx)
        {
            var expense = new Expense(createExpenseDto.Date, createExpenseDto.Amount, createExpenseDto.Description, createExpenseDto.PaymentStatus, createExpenseDto.SubCategoryId, createExpenseDto.Observation);

            await _expenseRepository.InsertExpense(expense, ctx);

            _cacheService.Remove(CacheKeys.Expense);

            return new CreateExpenseResponseDto(expense.Id);
        }

        public async Task<IEnumerable<ExpenseResponseDto>> GetAll(ExpenseFilterDto expenseFilterDto, CancellationToken ctx)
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

            var cachedExpenses = _cacheService.Get<IEnumerable<ExpenseResponseDto>>(CacheKeys.Expense);

            if (cachedExpenses != null)
            {
                return cachedExpenses;
            }

            var expenses = await _expenseRepository.GetAllExpenses(startDate, endDate, ctx);

            var expensesDto = expenses.Select(expense => new ExpenseResponseDto
            {
                Id = expense.Id,
                Date = expense.Date,
                Amount = expense.Amount,
                Description = expense.Description,
                PaymentStatus = expense.PaymentStatus,
                SubCategoryId = expense.SubCategoryId,
                SubCategoryName = expense.SubCategoryName,
                Observation = expense.Observation
            });

            _cacheService.Set(CacheKeys.Expense, expensesDto);

            return expensesDto;
        }

        public async Task Delete(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _expenseRepository.Delete(id, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForExpense(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Expense);
        }

        public async Task Patch(Guid id, UpdateStatusDto updateStatusDto, CancellationToken ctx)
        {
            var rowsAffected = await _expenseRepository.Patch(id, updateStatusDto.PaymentStatus, ctx);

            if(rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForExpense(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Expense);
        }

        public async Task Put(Guid id, UpdateExpenseDto updateExpenseDto, CancellationToken ctx)
        {
            var rowsAffected = await _expenseRepository.Put(id, updateExpenseDto, ctx);

            if (rowsAffected == 0)
            {
                throw new ExpenseIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForExpense(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Expense);
        }

        private static string GetCacheKeyForExpense(Guid id) => string.Format(CacheKeys.ExpenseKey, id);
    }
}
