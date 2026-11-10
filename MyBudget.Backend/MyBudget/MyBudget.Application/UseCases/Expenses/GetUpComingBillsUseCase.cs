using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class GetUpComingBillsUseCase(IExpenseRepository expenseRepository, ICurrentUserService currentUserService) : IGetUpComingBillsUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public async Task<IEnumerable<GetUpComingBillsDto>> GetUpComingBills(CancellationToken ctx)
        {
            var userId = _currentUserService.GetUserId();

            var upComingBills = await _expenseRepository.GetUpComingBillsAsync(userId, ctx);

            var upComingBillsDto = upComingBills.Select(bills => new GetUpComingBillsDto
            {
                Id = bills.Id,
                Amount = bills.Amount,
                Description = bills.Description,
                PaymentMethod = bills.PaymentMethod,
                PaymentCardId = bills.PaymentCardId,
                DueDate = bills.DueDate
            });

            return upComingBillsDto;
        }
    }
}