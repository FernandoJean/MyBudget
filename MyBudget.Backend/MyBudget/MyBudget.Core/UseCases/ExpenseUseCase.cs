namespace MyBudget.Core.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Entities;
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
    }
}
