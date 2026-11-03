namespace MyBudget.Application.UseCases.PaymentCards.Interfaces
{
    public interface IDeletePaymentCardUseCase
    {
        Task DeletePaymentCard(Guid id, CancellationToken ctx);
    }
}