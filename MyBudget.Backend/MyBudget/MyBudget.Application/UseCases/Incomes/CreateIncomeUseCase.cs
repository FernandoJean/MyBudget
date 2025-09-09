using MyBudget.Application.UseCases.Incomes.Interfaces;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Incomes
{
    public sealed class CreateIncomeUseCase(IIncomeRepository incomeRepository, ICacheService cacheService) : ICreateIncomeUseCase
    {
        private readonly IIncomeRepository _incomeRepository = incomeRepository;
        private readonly ICacheService _cacheService = cacheService;

        public async Task<IncomeResponseDto> CreateIncome(CreateIncomeRequestDto createIncomeDto, CancellationToken ctx)
        {
            var income = new Income(createIncomeDto.Date, createIncomeDto.Description, createIncomeDto.Amount);

            await _incomeRepository.InsertIncome(income, ctx);

            _cacheService.Remove(CacheKeys.Income);

            return new IncomeResponseDto
            {
                Id = income.Id,
                Date = income.Date,
                Description = income.Description,
                Amount = income.Amount
            };
        }
    }
}
