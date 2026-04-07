using Moq;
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
        private readonly GetBurndownDataUseCase _useCase;

        public GetBurndownDataUseCaseTests()
        {
            _incomeRepositoryMock = new Mock<IIncomeRepository>();
            _expenseRepositoryMock = new Mock<IExpenseRepository>();

            _useCase = new GetBurndownDataUseCase(
                _incomeRepositoryMock.Object,
                _expenseRepositoryMock.Object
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
                .Setup(x => x.GetByDateRangeAsync(startDate, endDate, ctx))
                .ReturnsAsync(incomes);

            _expenseRepositoryMock
                .Setup(x => x.GetByDateRangeAsync(startDate, endDate, ctx))
                .ReturnsAsync(expenses);

            // Act
            BurndownChartResponseDto result =
                await _useCase.GetBurndownData(startDate, endDate, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.TransactionDate.Count);

            // Dia 01
            Assert.Equal("01/01", result.TransactionDate[0].TransactionDate);
            Assert.Equal(2000, result.TransactionDate[0].Salary);
            Assert.Equal(1000, result.TransactionDate[0].Cost);
            Assert.Equal(0, result.TransactionDate[0].UnpaidCost);

            // Dia 02
            Assert.Equal("02/01", result.TransactionDate[1].TransactionDate);
            Assert.Equal(4000, result.TransactionDate[1].Salary);
            Assert.Equal(1000, result.TransactionDate[1].Cost);
            Assert.Equal(500, result.TransactionDate[1].UnpaidCost);

            // Dia 03
            Assert.Equal("03/01", result.TransactionDate[2].TransactionDate);
            Assert.Equal(3300, result.TransactionDate[2].Salary);
            Assert.Equal(1700, result.TransactionDate[2].Cost);
            Assert.Equal(500, result.TransactionDate[2].UnpaidCost);
        }

        [Fact]
        public async Task GetBurndownData_WhenNoData_ReturnsZeroedDailyData()
        {
            // Arrange
            var ctx = CancellationToken.None;

            var startDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = new DateTime(2025, 1, 2, 0, 0, 0, DateTimeKind.Utc);

            _incomeRepositoryMock
                .Setup(x => x.GetByDateRangeAsync(startDate, endDate, ctx))
                .ReturnsAsync(new List<Income>());

            _expenseRepositoryMock
                .Setup(x => x.GetByDateRangeAsync(startDate, endDate, ctx))
                .ReturnsAsync(new List<Expense>());

            // Act
            var result = await _useCase.GetBurndownData(startDate, endDate, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.TransactionDate.Count);

            foreach (var day in result.TransactionDate)
            {
                Assert.Equal(0, day.Salary);
                Assert.Equal(0, day.Cost);
                Assert.Equal(0, day.UnpaidCost);
            }
        }
    }
}