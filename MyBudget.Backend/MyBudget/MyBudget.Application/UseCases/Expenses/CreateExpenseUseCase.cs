using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class CreateExpenseUseCase(IExpenseRepository expenseRepository, ICacheService cacheService) : ICreateExpenseUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<CreateExpenseResponseDto> CreateExpense(CreateExpenseRequestDto createExpenseDto, CancellationToken ctx)
        {
            var expense = new Expense(createExpenseDto.Date, createExpenseDto.Amount, createExpenseDto.Description, createExpenseDto.PaymentStatus, createExpenseDto.SubCategoryId, createExpenseDto.Observation);

            await _expenseRepository.InsertExpense(expense, ctx);

            _cacheService.Remove(CacheKeys.Expense);

            return new CreateExpenseResponseDto
            {
                Id = expense.Id
            };
        }
    }
}
