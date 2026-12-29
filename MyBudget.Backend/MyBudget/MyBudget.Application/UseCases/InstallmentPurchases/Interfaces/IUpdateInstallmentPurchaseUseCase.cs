using MyBudget.Domain.Dtos.InstallmentPurchase;

namespace MyBudget.Application.UseCases.InstallmentPurchases.Interfaces
{
    public interface IUpdateInstallmentPurchaseUseCase
    {
        Task UpdateAsync(Guid id, UpdateInstallmentPurchaseRequestDto updateDto, CancellationToken ctx);
    }
}