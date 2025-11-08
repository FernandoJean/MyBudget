using MyBudget.Domain.Dtos.Charts;

namespace MyBudget.Application.UseCases.Charts.Interfaces
{
    public interface IGetBurndownDataUseCase
    {
        Task<BurndownChartResponseDto> GetBurndownData(DateTime startDate, DateTime endDate, CancellationToken ctx);
    }
}
