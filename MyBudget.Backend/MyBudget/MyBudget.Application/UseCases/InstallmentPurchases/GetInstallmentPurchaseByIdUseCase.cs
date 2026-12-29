using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Application.UseCases.InstallmentPurchases.Exceptions;
using MyBudget.Application.UseCases.InstallmentPurchases.Interfaces;
using MyBudget.Domain.Dtos.InstallmentPurchase;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.InstallmentPurchases
{
    public sealed class GetInstallmentPurchaseByIdUseCase(IInstallmentPurchaseRepository installmentPurchaseRepository, IGetExpensesByInstallmentPurchaseIdUseCase getExpensesByInstallmentPurchaseIdUseCase, ICurrentUserService currentUserService) : IGetInstallmentPurchaseByIdUseCase
    {
        private readonly IInstallmentPurchaseRepository _installmentPurchaseRepository = installmentPurchaseRepository;
        private readonly IGetExpensesByInstallmentPurchaseIdUseCase _getExpensesByInstallmentPurchaseIdUseCase = getExpensesByInstallmentPurchaseIdUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<InstallmentPurchaseDetailResponseDto> GetById(Guid id, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var purchase = await _installmentPurchaseRepository.GetByIdAsync(id, userId, ctx)
                ?? throw new InstallmentPurchaseIdNotFoundException(id);

            var expenses = await _getExpensesByInstallmentPurchaseIdUseCase.GetExpensesByInstallmentPurchaseId(id, ctx);

            return new InstallmentPurchaseDetailResponseDto
            {
                Purchase = purchase,
                Installments = expenses.Select(e => new InstallmentDto
                {
                    ExpenseId = e.Id,
                    Number = e.InstallmentNumber!.Value,
                    Amount = e.Amount,
                    DueDate = e.DueDate,
                    PaymentStatus = e.PaymentStatus
                }).ToList()
            };
        }
    }
}