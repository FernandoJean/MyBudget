using MyBudget.Domain.Dtos.InstallmentPurchase;

namespace MyBudget.Application.UseCases.InstallmentPurchases.Interfaces
{
    public interface IGetInstallmentPurchaseByIdUseCase
    {
        Task<InstallmentPurchaseDetailResponseDto> GetById(Guid id, CancellationToken ctx);
    }
}