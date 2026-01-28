using Moq;
using MyBudget.Application.UseCases.Charts;
using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Tests.Unit.UseCases.Charts
{
    public sealed class GetExpenseByCategoryUseCaseTests
    {
        private readonly Mock<IExpenseRepository> _expenseRepositoryMock;
        private readonly GetExpenseByCategoryUseCase _useCase;

        public GetExpenseByCategoryUseCaseTests()
        {
            _expenseRepositoryMock = new Mock<IExpenseRepository>();
            _useCase = new GetExpenseByCategoryUseCase(_expenseRepositoryMock.Object);
        }

        [Fact]
        public async Task GetExpensesByCategory_WhenRepositoryReturnsData_ReturnsMappedResponse()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var startDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = new DateTime(2025, 1, 31, 0, 0, 0, DateTimeKind.Utc);

            var categoriesResult = new List<CategoryExpenseDto>
            {
                new() {
                    CategoryName = "Alimentação",
                    Total = 1200
                },
                new() {
                    CategoryName = "Moradia",
                    Total = 2500
                }
            };

            _expenseRepositoryMock
                .Setup(r => r.GetExpensesByCategoryAsync(startDate, endDate, ctx))
                .ReturnsAsync(categoriesResult);

            // Act
            var result = await _useCase.GetExpensesByCategory(startDate, endDate, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(startDate, result.StartDate);
            Assert.Equal(endDate, result.EndDate);
            Assert.Equal(categoriesResult, result.Categories);

            _expenseRepositoryMock.Verify(
                r => r.GetExpensesByCategoryAsync(startDate, endDate, ctx),
                Times.Once);
        }

        [Fact]
        public async Task GetExpensesByCategory_WhenRepositoryReturnsEmptyList_ReturnsEmptyCategories()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var startDate = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = new DateTime(2025, 2, 28, 0, 0, 0, DateTimeKind.Utc);

            _expenseRepositoryMock
                .Setup(r => r.GetExpensesByCategoryAsync(startDate, endDate, ctx))
                .ReturnsAsync(Enumerable.Empty<CategoryExpenseDto>());

            // Act
            var result = await _useCase.GetExpensesByCategory(startDate, endDate, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(startDate, result.StartDate);
            Assert.Equal(endDate, result.EndDate);
            Assert.NotNull(result.Categories);
            Assert.Empty(result.Categories);

            _expenseRepositoryMock.Verify(
                r => r.GetExpensesByCategoryAsync(startDate, endDate, ctx),
                Times.Once);
        }
    }
}