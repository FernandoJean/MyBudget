using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses.Exceptions;

namespace MyBudget.Application.Services
{
    public sealed class BalanceService(IGetBalanceUseCase getBalanceUseCase) : IBalanceService
    {
        private readonly IGetBalanceUseCase _getBalanceUseCase = getBalanceUseCase;

        public async Task ValidateSufficientBalance(double amount, CancellationToken ctx)
        {
            var lastBalance = await _getBalanceUseCase.GetBalance(ctx);

            if (lastBalance < amount)
            {
                throw new InsufficientBalanceException();
            }
        }

        public async Task<double> CalculateBalanceAfterDebit(double amount, CancellationToken ctx)
        {
            var lastBalance = await _getBalanceUseCase.GetBalance(ctx);
            var newBalance = lastBalance - amount;

            return newBalance;
        }

        public async Task<double> CalculateBalanceAfterCredit(double amount, CancellationToken ctx)
        {
            var lastBalance = await _getBalanceUseCase.GetBalance(ctx);
            var newBalance = lastBalance + amount;

            return newBalance;
        }
    }
}
