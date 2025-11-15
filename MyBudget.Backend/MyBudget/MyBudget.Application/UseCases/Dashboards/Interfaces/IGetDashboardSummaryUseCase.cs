using MyBudget.Domain.Dtos.Dashboard;

namespace MyBudget.Application.UseCases.Dashboards.Interfaces
{
    public interface IGetDashboardSummaryUseCase
    {
        Task<DashboardSummaryResponseDto> GetDashboardSummary(CancellationToken ctx);
    }
}