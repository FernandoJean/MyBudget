namespace MyBudget.Core.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Dtos.Expense;
    using MyBudget.Core.Dtos.Income;
    using MyBudget.Core.Entities;
    using MyBudget.Core.Exceptions.Expense;
    using MyBudget.Core.Exceptions.Income;
    using MyBudget.Core.Helpers;
    using MyBudget.Core.Interfaces.Repositories;
    using MyBudget.Core.Interfaces.Services;
    using MyBudget.Core.Interfaces.UseCases;
    using System.Collections.Generic;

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

        public async Task<IEnumerable<IncomeResponseDto>> GetAll(FilterDateDto filterDateDto, CancellationToken ctx)
        {
            var (startDate, endDate) = DateFilterHelper.BuildDateRange(filterDateDto);

            var cachedIncomes = _cacheService.Get<IEnumerable<IncomeResponseDto>>(CacheKeys.Income);

            if (cachedIncomes != null)
            {
                return cachedIncomes;
            }

            var expenses = await _incomeRepository.GetAllIncomes(startDate, endDate, ctx);

            var expensesDto = expenses.Select(expense => new IncomeResponseDto
            {
                Id = expense.Id,
                Date = expense.Date,
                Amount = expense.Amount,
                Description = expense.Description,
            });

            _cacheService.Set(CacheKeys.Expense, expensesDto);

            return expensesDto;
        }

        public async Task Delete(Guid id, CancellationToken ctx)
        {
            var rowsAffected = await _incomeRepository.Delete(id, ctx);

            if (rowsAffected == 0)
            {
                throw new IncomeIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForIncome(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Income);
        }

        public async Task Put(Guid id, UpdateIncomeDto updateIncomeDto, CancellationToken ctx)
        {
            var rowsAffected = await _incomeRepository.Put(id, updateIncomeDto, ctx);

            if (rowsAffected == 0)
            {
                throw new IncomeIdNotFoundException(id);
            }

            var cacheKey = GetCacheKeyForIncome(id);
            _cacheService.Remove(cacheKey);
            _cacheService.Remove(CacheKeys.Income);
        }

        private static string GetCacheKeyForIncome(Guid id) => string.Format(CacheKeys.IncomeKey, id);
    }
}