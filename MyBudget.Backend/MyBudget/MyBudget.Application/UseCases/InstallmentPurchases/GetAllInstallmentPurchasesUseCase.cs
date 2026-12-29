using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.InstallmentPurchases.Interfaces;
using MyBudget.Domain.Dtos.InstallmentPurchase;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.InstallmentPurchases
{
    public sealed class GetAllInstallmentPurchasesUseCase(IInstallmentPurchaseRepository installmentPurchaseRepository, ICurrentUserService currentUserService) : IGetAllInstallmentPurchasesUseCase
    {
        private readonly IInstallmentPurchaseRepository _installmentPurchaseRepository = installmentPurchaseRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<IEnumerable<InstallmentPurchaseResponseDto>> GetAll(CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            return await _installmentPurchaseRepository.GetAllAsync(userId, ctx);
        }
    }
}