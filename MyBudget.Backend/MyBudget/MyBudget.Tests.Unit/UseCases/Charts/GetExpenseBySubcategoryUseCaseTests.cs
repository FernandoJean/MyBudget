using Moq;
using MyBudget.Application.UseCases.Charts;
using MyBudget.Domain.Dtos.Charts;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Tests.Unit.UseCases.Charts
{
    public sealed class GetExpenseBySubcategoryUseCaseTests
    {
        private readonly Mock<IExpenseRepository> _expenseRepositoryMock;
        private readonly GetExpenseBySubcategoryUseCase _useCase;

        public GetExpenseBySubcategoryUseCaseTests()
        {
            _expenseRepositoryMock = new Mock<IExpenseRepository>();
            _useCase = new GetExpenseBySubcategoryUseCase(_expenseRepositoryMock.Object);
        }

        [Fact]
        public async Task GetExpensesBySubcategory_WhenRepositoryReturnsData_ReturnsMappedResponse()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var startDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = new DateTime(2025, 1, 31, 0, 0, 0, DateTimeKind.Utc);

            var subcategoriesResult = new List<SubcategoryExpenseDto>
            {
                new() {
                    SubcategoryName = "Supermercado",
                    Total = 900
                },
                new() {
                    SubcategoryName = "Restaurante",
                    Total = 450
                }
            };

            _expenseRepositoryMock
                .Setup(r => r.GetExpensesBySubcategoryAsync(startDate, endDate, ctx))
                .ReturnsAsync(subcategoriesResult);

            // Act
            var result =
                await _useCase.GetExpensesBySubcategory(startDate, endDate, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(startDate, result.StartDate);
            Assert.Equal(endDate, result.EndDate);
            Assert.Equal(subcategoriesResult, result.Subcategories);

            _expenseRepositoryMock.Verify(
                r => r.GetExpensesBySubcategoryAsync(startDate, endDate, ctx),
                Times.Once);
        }

        [Fact]
        public async Task GetExpensesBySubcategory_WhenRepositoryReturnsEmptyList_ReturnsEmptySubcategories()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var startDate = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = new DateTime(2025, 2, 28, 0, 0, 0, DateTimeKind.Utc);

            _expenseRepositoryMock
                .Setup(r => r.GetExpensesBySubcategoryAsync(startDate, endDate, ctx))
                .ReturnsAsync(Enumerable.Empty<SubcategoryExpenseDto>());

            // Act
            var result =
                await _useCase.GetExpensesBySubcategory(startDate, endDate, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(startDate, result.StartDate);
            Assert.Equal(endDate, result.EndDate);
            Assert.NotNull(result.Subcategories);
            Assert.Empty(result.Subcategories);

            _expenseRepositoryMock.Verify(
                r => r.GetExpensesBySubcategoryAsync(startDate, endDate, ctx),
                Times.Once);
        }

        [Fact]
        public async Task GetExpensesBySubcategory_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var startDate = new DateTime(2025, 3, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = new DateTime(2025, 3, 31, 0, 0, 0, DateTimeKind.Utc);

            _expenseRepositoryMock
                .Setup(r => r.GetExpensesBySubcategoryAsync(startDate, endDate, ctx))
                .ThrowsAsync(new InvalidOperationException("db error"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _useCase.GetExpensesBySubcategory(startDate, endDate, ctx));

            _expenseRepositoryMock.Verify(
                r => r.GetExpensesBySubcategoryAsync(startDate, endDate, ctx),
                Times.Once);
        }
    }
}
