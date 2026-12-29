using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Application.UseCases.InstallmentPurchases.Exceptions;
using MyBudget.Application.UseCases.InstallmentPurchases.Interfaces;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.InstallmentPurchases
{
    public sealed class DeleteInstallmentPurchaseUseCase(IInstallmentPurchaseRepository installmentPurchaseRepository, IGetExpensesByInstallmentPurchaseIdUseCase getExpensesByInstallmentPurchaseIdUseCase, IDeleteExpenseUseCase deleteExpenseUseCase, ICurrentUserService currentUserService, ICacheService cacheService) : IDeleteInstallmentPurchaseUseCase
    {
        private readonly IInstallmentPurchaseRepository _installmentPurchaseRepository = installmentPurchaseRepository;
        private readonly IGetExpensesByInstallmentPurchaseIdUseCase _getExpensesByInstallmentPurchaseIdUseCase = getExpensesByInstallmentPurchaseIdUseCase;
        private readonly IDeleteExpenseUseCase _deleteExpenseUseCase = deleteExpenseUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;
        private readonly ICacheService _cacheService = cacheService;

        public async Task DeleteInstallmentPurchase(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            _ = await _installmentPurchaseRepository.GetByIdAsync(id, userId, ctx)
                ?? throw new InstallmentPurchaseIdNotFoundException(id);

            var expenses = await _getExpensesByInstallmentPurchaseIdUseCase.GetExpensesByInstallmentPurchaseId(id, ctx);

            foreach (var expense in expenses)
            {
                if (expense.PaymentStatus == PaymentStatus.Unpaid)
                {
                    await _deleteExpenseUseCase.DeleteExpense(expense.Id, ctx);
                }

                _cacheService.Remove(string.Format(CacheKeys.ExpenseById, expense.Id, userId));
            }

            await _installmentPurchaseRepository.DeleteAsync(id, userId, ctx);

            _cacheService.Remove(string.Format(CacheKeys.ExpenseAll, userId));
        }
    }
}