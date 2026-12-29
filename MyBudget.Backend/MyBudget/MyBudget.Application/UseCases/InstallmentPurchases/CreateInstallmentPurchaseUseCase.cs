using MyBudget.Application.Resources.Exceptions;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Application.UseCases.InstallmentPurchases.Exceptions;
using MyBudget.Application.UseCases.InstallmentPurchases.Interfaces;
using MyBudget.Application.UseCases.PaymentCards.Interfaces;
using MyBudget.Application.UseCases.Subcategories.Interfaces;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Dtos.InstallmentPurchase;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.InstallmentPurchases
{
    public sealed class CreateInstallmentPurchaseUseCase(IInstallmentPurchaseRepository installmentPurchaseRepository, ICreateExpenseUseCase createExpenseUseCase, IGetAllSubcategoriesUseCase getSubcategoriesUseCase, IGetPaymentCardByIdUseCase getPaymentCardByIdUseCase, ICurrentUserService currentUserService) : ICreateInstallmentPurchaseUseCase
    {
        private readonly IInstallmentPurchaseRepository _installmentPurchaseRepository = installmentPurchaseRepository;
        private readonly ICreateExpenseUseCase _createExpenseUseCase = createExpenseUseCase;
        private readonly IGetAllSubcategoriesUseCase _getSubcategoriesUseCase = getSubcategoriesUseCase;
        private readonly IGetPaymentCardByIdUseCase _getPaymentCardByIdUseCase = getPaymentCardByIdUseCase;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<CreateInstallmentPurchaseResponseDto> CreateInstallmentPurchase(CreateInstallmentPurchaseRequestDto requestDto, CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            if (requestDto.PaymentMethod is not (PaymentMethod.CreditCard or PaymentMethod.BankSlip or PaymentMethod.Financing))
            {
                throw new InvalidInstallmentPurchaseException(InstallmentPurchaseResources.InvalidPaymentMethod);
            }

            if (requestDto.InitialInstallment > requestDto.InstallmentCount)
            {
                throw new InvalidInstallmentPurchaseException(InstallmentPurchaseResources.InvalidInitialInstallment);
            }

            var subcategories = await _getSubcategoriesUseCase.GetAllSubcategories(ctx);

            if (!subcategories.Any(s => s.Id == requestDto.SubCategoryId))
            {
                throw new InvalidInstallmentPurchaseException(InstallmentPurchaseResources.SubcategoryNotFound);
            }

            Guid? paymentCardId = null;

            if (requestDto.PaymentMethod == PaymentMethod.CreditCard)
            {
                paymentCardId = requestDto.PaymentCardId
                    ?? throw new InvalidInstallmentPurchaseException(InstallmentPurchaseResources.PaymentCardRequired);

                _ = await _getPaymentCardByIdUseCase.GetPaymentCardById(paymentCardId.Value, ctx);
            }

            var purchase = new InstallmentPurchase(
                userId,
                requestDto.SubCategoryId,
                paymentCardId,
                requestDto.PaymentMethod,
                requestDto.Title,
                requestDto.TotalAmount,
                requestDto.InstallmentAmount,
                requestDto.InstallmentCount,
                requestDto.InitialInstallment,
                requestDto.FirstDueDate!.Value,
                requestDto.Observation
            );

            if (purchase.InstallmentAmount <= 0 || purchase.TotalAmount > 99999999.99m)
            {
                throw new InvalidInstallmentPurchaseException(InstallmentPurchaseResources.InvalidAmount);
            }

            await _installmentPurchaseRepository.AddAsync(purchase, ctx);

            foreach (var expense in purchase.GenerateInstallments())
            {
                await _createExpenseUseCase.CreateExpense(new CreateExpenseRequestDto
                {
                    TransactionDate = expense.TransactionDate,
                    Amount = expense.Amount,
                    Description = expense.Description,
                    PaymentStatus = expense.PaymentStatus,
                    PaymentMethod = expense.PaymentMethod,
                    PaymentCardId = expense.PaymentCardId,
                    SubCategoryId = expense.SubcategoryId,
                    Observation = expense.Observation,
                    DueDate = expense.DueDate,
                    InstallmentPurchaseId = expense.InstallmentPurchaseId,
                    InstallmentNumber = expense.InstallmentNumber
                }, ctx);
            }

            return new CreateInstallmentPurchaseResponseDto { Id = purchase.Id };
        }
    }
}