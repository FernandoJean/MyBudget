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

        public async Task<Expense> Post(ExpenseDto expenseDto, CancellationToken ctx)
        {
            var expense = new Expense(expenseDto.Date, expenseDto.Amount, expenseDto.Description, expenseDto.PaymentStatus);

            await _expenseRepository.InsertExpense(expense, ctx);

            _cacheService.Remove(CacheKeys.Expense);

            return expense;
        }
    }
}
