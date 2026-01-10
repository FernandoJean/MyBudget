using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Application.UseCases.Expenses
{
    public sealed class GetUpComingBillsUseCase(IExpenseRepository expenseRepository) : IGetUpComingBillsUseCase
    {
        private readonly IExpenseRepository _expenseRepository = expenseRepository;

        public async Task<IEnumerable<GetUpComingBillsDto>> GetUpComingBills(CancellationToken ctx)
        {
            var upComingBills = await _expenseRepository.GetUpComingBillsAsync(ctx);

            var upComingBillsDto = upComingBills.Select(bills => new GetUpComingBillsDto
            {
                Id = bills.Id,
                Amount = bills.Amount,
                Description = bills.Description,
                DueDate = bills.DueDate
            });

            return upComingBillsDto;
        }
    }
}
