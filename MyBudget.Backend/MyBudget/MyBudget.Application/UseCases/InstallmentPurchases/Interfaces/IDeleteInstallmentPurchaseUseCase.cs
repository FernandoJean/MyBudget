namespace MyBudget.Application.UseCases.InstallmentPurchases.Interfaces
{
    public interface IDeleteInstallmentPurchaseUseCase
    {
        Task DeleteInstallmentPurchase(Guid id, CancellationToken ctx);
    }
}