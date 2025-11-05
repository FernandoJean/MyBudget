using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses.Exceptions;

namespace MyBudget.Application.Services
{
    public sealed class BalanceService(IGetBalanceUseCase getBalanceUseCase) : IBalanceService
    {
        private readonly IGetBalanceUseCase _getBalanceUseCase = getBalanceUseCase;

        public async Task ValidateSufficientBalance(decimal amount, CancellationToken ctx)
        {
            var lastBalance = await _getBalanceUseCase.GetBalance(ctx);

            if (lastBalance < amount)
            {
                throw new InsufficientBalanceException();
            }
        }

        public async Task<decimal> CalculateBalanceAfterDebit(decimal amount, CancellationToken ctx)
        {
            var lastBalance = await _getBalanceUseCase.GetBalance(ctx);
            var newBalance = lastBalance - amount;

            return newBalance;
        }

        public async Task<decimal> CalculateBalanceAfterCredit(decimal amount, CancellationToken ctx)
        {
            var lastBalance = await _getBalanceUseCase.GetBalance(ctx);
            var newBalance = lastBalance + amount;

            return newBalance;
        }
    }
}
