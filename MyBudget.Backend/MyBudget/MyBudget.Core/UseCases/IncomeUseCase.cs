namespace MyBudget.Core.UseCases
{
    using MyBudget.Core.Dtos.Income;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Helpers;
    using MyBudget.Core.Interfaces.Repositories;
    using MyBudget.Core.Interfaces.Services;
    using MyBudget.Core.Interfaces.UseCases;

    public sealed class IncomeUseCase : IIncomeUseCase
    {
        private readonly IIncomeRepository _incomeRepository;
        private readonly ICacheService _cacheService;

        public IncomeUseCase(IIncomeRepository incomeRepository, ICacheService cacheService)
        {
            _incomeRepository = incomeRepository;
            _cacheService = cacheService;
        }

        public async Task<Income> Post(CreateIncomeRequestDto createIncomeDto, CancellationToken ctx)
        {
            var income = new Income(createIncomeDto.Date, createIncomeDto.Description, createIncomeDto.Amount);

            await _incomeRepository.InsertIncome(income, ctx);

            _cacheService.Remove(CacheKeys.Income);

            return income;
        }
    }
}
