using MyBudget.Domain.Entities;

namespace MyBudget.Application.UseCases.Expenses.Interfaces
{
    public interface IGetExpensesByInstallmentPurchaseIdUseCase
    {
        Task<IEnumerable<Expense>> GetExpensesByInstallmentPurchaseId(Guid installmentPurchaseId, CancellationToken ctx);
    }
}