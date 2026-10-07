using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Dashboards;
using MyBudget.Domain.Dtos.Dashboard;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Tests.Unit.UseCases.Dashboards
{
    public sealed class GetDashboardSummaryUseCaseTests
    {
        private readonly Mock<IIncomeRepository> _incomeRepositoryMock;
        private readonly Mock<IExpenseRepository> _expenseRepositoryMock;
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;
        private readonly Guid _userId;
        private readonly GetDashboardSummaryUseCase _useCase;

        public GetDashboardSummaryUseCaseTests()
        {
            _incomeRepositoryMock = new Mock<IIncomeRepository>();
            _expenseRepositoryMock = new Mock<IExpenseRepository>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _userId = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.GetUserId()).Returns(_userId);

            _useCase = new GetDashboardSummaryUseCase(
                _incomeRepositoryMock.Object,
                _expenseRepositoryMock.Object,
                _currentUserServiceMock.Object
            );
        }

        [Fact]
        public async Task GetDashboardSummary_WhenCalled_ReturnsCorrectSummary()
        {
            // Arrange
            var ctx = CancellationToken.None;

            var today = DateTime.UtcNow;
            var currentMonth = today.Month;
            var currentYear = today.Year;

            var previous = today.AddMonths(-1);
            var previousMonth = previous.Month;
            var previousYear = previous.Year;

            _incomeRepositoryMock
                .Setup(x => x.GetTotalIncomeAsync(_userId, currentYear, currentMonth, ctx))
                .ReturnsAsync(10_000m);

            _expenseRepositoryMock
                .Setup(x => x.GetTotalExpenseAsync(_userId, currentYear, currentMonth, ctx))
                .ReturnsAsync(4_000m);

            _incomeRepositoryMock
                .Setup(x => x.GetTotalIncomeAsync(_userId, previousYear, previousMonth, ctx))
                .ReturnsAsync(8_000m);

            _expenseRepositoryMock
                .Setup(x => x.GetTotalExpenseAsync(_userId, previousYear, previousMonth, ctx))
                .ReturnsAsync(3_000m);

            // Act
            DashboardSummaryResponseDto result = await _useCase.GetDashboardSummary(ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10_000m, result.TotalIncomeMonth);
            Assert.Equal(4_000m, result.TotalExpenseMonth);
            Assert.Equal(6_000m, result.BalanceMonth);
            Assert.Equal(5_000m, result.PreviousMonthBalance);

            _incomeRepositoryMock.Verify(
                x => x.GetTotalIncomeAsync(_userId, currentYear, currentMonth, ctx),
                Times.Once);

            _expenseRepositoryMock.Verify(
                x => x.GetTotalExpenseAsync(_userId, currentYear, currentMonth, ctx),
                Times.Once);

            _incomeRepositoryMock.Verify(
                x => x.GetTotalIncomeAsync(_userId, previousYear, previousMonth, ctx),
                Times.Once);

            _expenseRepositoryMock.Verify(
                x => x.GetTotalExpenseAsync(_userId, previousYear, previousMonth, ctx),
                Times.Once);
        }

        [Fact]
        public async Task GetDashboardSummary_WhenNoData_ReturnsZeroedValues()
        {
            // Arrange
            var ctx = CancellationToken.None;

            _incomeRepositoryMock
                .Setup(x => x.GetTotalIncomeAsync(_userId, It.IsAny<int>(), It.IsAny<int>(), ctx))
                .ReturnsAsync(0m);

            _expenseRepositoryMock
                .Setup(x => x.GetTotalExpenseAsync(_userId, It.IsAny<int>(), It.IsAny<int>(), ctx))
                .ReturnsAsync(0m);

            // Act
            var result = await _useCase.GetDashboardSummary(ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0m, result.TotalIncomeMonth);
            Assert.Equal(0m, result.TotalExpenseMonth);
            Assert.Equal(0m, result.BalanceMonth);
            Assert.Equal(0m, result.PreviousMonthBalance);
        }
    }
}