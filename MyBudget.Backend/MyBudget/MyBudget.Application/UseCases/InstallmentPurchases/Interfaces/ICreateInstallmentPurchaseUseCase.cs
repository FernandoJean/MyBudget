using MyBudget.Domain.Dtos.InstallmentPurchase;

namespace MyBudget.Application.UseCases.InstallmentPurchases.Interfaces
{
    public interface ICreateInstallmentPurchaseUseCase
    {
        Task<CreateInstallmentPurchaseResponseDto> CreateInstallmentPurchase(CreateInstallmentPurchaseRequestDto requestDto, CancellationToken ctx);
    }
}