using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Charts;
using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Tests.Unit.UseCases.Charts
{
    public sealed class GetBurndownDataUseCaseTests
    {
        private readonly Mock<IIncomeRepository> _incomeRepositoryMock;
        private readonly Mock<IExpenseRepository> _expenseRepositoryMock;
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;
        private readonly GetBurndownDataUseCase _useCase;
        private readonly Guid _userId;

        public GetBurndownDataUseCaseTests()
        {
            _incomeRepositoryMock = new Mock<IIncomeRepository>();
            _expenseRepositoryMock = new Mock<IExpenseRepository>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _userId = Guid.NewGuid();

            _currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(_userId);

            _useCase = new GetBurndownDataUseCase(
                _incomeRepositoryMock.Object,
                _expenseRepositoryMock.Object,
                _currentUserServiceMock.Object
            );
        }

        [Fact]
        public async Task GetBurndownData_WhenDataExists_ReturnsCorrectAccumulatedValues()
        {
            // Arrange
            var ctx = CancellationToken.None;

            var startDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = new DateTime(2025, 1, 3, 0, 0, 0, DateTimeKind.Utc);

            var incomes = new List<Income>
            {
                new() { TransactionDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), Amount = 3000 },
                new() { TransactionDate = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc), Amount = 2000 }
            };

            var expenses = new List<Expense>
            {
                new Expense
                {
                    TransactionDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    Amount = 1000,
                    PaymentStatus = PaymentStatus.Paid
                },
                new Expense
                {
                    TransactionDate = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                    Amount = 500,
                    PaymentStatus = PaymentStatus.Unpaid
                },
                new Expense
                {
                    TransactionDate = new DateTime(2025, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                    Amount = 700,
                    PaymentStatus = PaymentStatus.Paid
                }
            };

            _incomeRepositoryMock
                .Setup(x => x.GetByDateRangeAsync(_userId, startDate, endDate, ctx))
                .ReturnsAsync(incomes);

            _expenseRepositoryMock
                .Setup(x => x.GetByDateRangeAsync(_userId, startDate, endDate, ctx))
                .ReturnsAsync(expenses);

            // Act
            BurndownChartResponseDto result =
                await _useCase.GetBurndownData(startDate, endDate, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.DailyData.Count);

            // Convertemos para List para permitir o acesso via índice [index]
            var dailyDataList = result.DailyData.ToList();

            // Dia 01
            Assert.Equal("01/01", dailyDataList[0].TransactionDate);
            Assert.Equal(2000, dailyDataList[0].Salary);
            Assert.Equal(1000, dailyDataList[0].Cost);
            Assert.Equal(0, dailyDataList[0].UnpaidCost);

            // Dia 02
            Assert.Equal("02/01", dailyDataList[1].TransactionDate);
            Assert.Equal(4000, dailyDataList[1].Salary);
            Assert.Equal(1000, dailyDataList[1].Cost);
            Assert.Equal(500, dailyDataList[1].UnpaidCost);

            // Dia 03
            Assert.Equal("03/01", dailyDataList[2].TransactionDate);
            Assert.Equal(3300, dailyDataList[2].Salary);
            Assert.Equal(1700, dailyDataList[2].Cost);
            Assert.Equal(500, dailyDataList[2].UnpaidCost);
        }

        [Fact]
        public async Task GetBurndownData_WhenNoData_ReturnsZeroedDailyData()
        {
            // Arrange
            var ctx = CancellationToken.None;

            var startDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc);

            _incomeRepositoryMock
                .Setup(x => x.GetByDateRangeAsync(_userId, startDate, endDate, ctx))
                .ReturnsAsync(new List<Income>());

            _expenseRepositoryMock
                .Setup(x => x.GetByDateRangeAsync(_userId, startDate, endDate, ctx))
                .ReturnsAsync(new List<Expense>());

            // Act
            var result = await _useCase.GetBurndownData(startDate, endDate, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.DailyData.Count);

            foreach (var day in result.DailyData)
            {
                Assert.Equal(0, day.Salary);
                Assert.Equal(0, day.Cost);
                Assert.Equal(0, day.UnpaidCost);
            }
        }
    }
}