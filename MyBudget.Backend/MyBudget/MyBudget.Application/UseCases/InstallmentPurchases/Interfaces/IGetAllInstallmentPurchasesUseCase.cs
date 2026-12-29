using MyBudget.Domain.Dtos.InstallmentPurchase;

namespace MyBudget.Application.UseCases.InstallmentPurchases.Interfaces
{
    public interface IGetAllInstallmentPurchasesUseCase
    {
        Task<IEnumerable<InstallmentPurchaseResponseDto>> GetAll(CancellationToken ctx);
    }
}