using MyBudget.Application.Resources.Exceptions;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Application.UseCases.InstallmentPurchases.Exceptions;
using MyBudget.Application.UseCases.InstallmentPurchases.Interfaces;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Dtos.InstallmentPurchase;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.InstallmentPurchases
{
    public sealed class UpdateInstallmentPurchaseUseCase(IInstallmentPurchaseRepository installmentPurchaseRepository, IGetExpensesByInstallmentPurchaseIdUseCase getExpensesByInstallmentPurchaseIdUseCase, IUpdateExpenseUseCase updateExpenseUseCase, IGetAllSubcategoriesUseCase getAllSubcategoriesUseCase, ICurrentUserService currentUserService) : IUpdateInstallmentPurchaseUseCase
    {
        private readonly IInstallmentPurchaseRepository _installmentPurchaseRepository = installmentPurchaseRepository;
        private readonly IGetExpensesByInstallmentPurchaseIdUseCase _getExpensesByInstallmentPurchaseIdUseCase = getExpensesByInstallmentPurchaseIdUseCase;
        private readonly IUpdateExpenseUseCase _updateExpenseUseCase = updateExpenseUseCase;
        private readonly IGetAllSubcategoriesUseCase _getAllSubcategoriesUseCase = getAllSubcategoriesUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task UpdateAsync(Guid id, UpdateInstallmentPurchaseRequestDto updateDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var purchase = await _installmentPurchaseRepository.GetByIdAsync(id, userId, ctx)
                ?? throw new InstallmentPurchaseIdNotFoundException(id);

            var subcategories = await _getAllSubcategoriesUseCase.GetAllSubcategories(ctx);

            if (!subcategories.Any(s => s.Id == updateDto.SubCategoryId))
            {
                throw new InvalidInstallmentPurchaseException(InstallmentPurchaseResources.SubcategoryNotFound);
            }

            await _installmentPurchaseRepository.UpdateAsync(id, userId, updateDto, ctx);

            var expenses = await _getExpensesByInstallmentPurchaseIdUseCase.GetExpensesByInstallmentPurchaseId(id, ctx);

            foreach (var expense in expenses)
            {
                var updateExpense = new UpdateExpenseRequestDto
                {
                    TransactionDate = expense.TransactionDate,
                    Amount = expense.Amount,
                    Description = $"{updateDto.Title.Trim()} ({expense.InstallmentNumber}/{purchase.InstallmentCount})",
                    SubCategoryId = updateDto.SubCategoryId,
                    PaymentStatus = expense.PaymentStatus,
                    PaymentMethod = expense.PaymentMethod,
                    PaymentCardId = expense.PaymentCardId,
                    Observation = expense.PaymentStatus == PaymentStatus.Unpaid ? updateDto.Observation : expense.Observation,
                    DueDate = expense.DueDate
                };

                await _updateExpenseUseCase.UpdateExpense(expense.Id, updateExpense, ctx);
            }
        }
    }
}