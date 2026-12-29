using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class GetExpensesByInstallmentPurchaseIdUseCase(IExpenseRepository expenseRepository, ICurrentUserService currentUserService) : IGetExpensesByInstallmentPurchaseIdUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<IEnumerable<Expense>> GetExpensesByInstallmentPurchaseId(Guid installmentPurchaseId, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            return await _expenseRepository.GetByInstallmentPurchaseIdAsync(installmentPurchaseId, userId, ctx);
        }
    }
}