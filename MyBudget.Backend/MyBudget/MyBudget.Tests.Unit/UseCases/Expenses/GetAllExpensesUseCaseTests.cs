using Moq;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Tests.Unit.UseCases.Expenses
{
    public sealed class GetAllExpensesUseCaseTests
    {
        [Fact]
        public async Task GetAllExpenses_ShouldReturnMappedExpenses()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();

            var start = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc);
            var end = new DateTime(2025, 01, 31, 23, 59, 59, DateTimeKind.Utc);

            var filter = new FilterDateDto
            {
                StartDate = start,
                EndDate = end
            };

            var expenses = new List<Expense>
            {
                new(
                    date: start.AddDays(1),
                    amount: 100m,
                    description: "Aluguel",
                    paymentStatus: PaymentStatus.Paid,
                    subcategoryId: Guid.NewGuid(),
                    observation: "Janeiro",
                    dueDate: start.AddDays(5))
                {
                    SubcategoryName = "Moradia"
                },
                new(
                    date: start.AddDays(10),
                    amount: 200m,
                    description: "Energia",
                    paymentStatus: PaymentStatus.Unpaid,
                    subcategoryId: Guid.NewGuid(),
                    observation: null,
                    dueDate: start.AddDays(15))
                {
                    SubcategoryName = null
                }
            };

            repoMock
                .Setup(r => r.GetAllAsync(
                    It.IsAny<DateTime?>(),
                    It.IsAny<DateTime?>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expenses);

            var useCase = new GetAllExpensesUseCase(repoMock.Object);

            // Act
            var result = await useCase.GetAllExpenses(filter, CancellationToken.None);
            var list = result.ToList();

            // Assert
            Assert.NotNull(list);
            Assert.Equal(expenses.Count, list.Count);

            for (int i = 0; i < expenses.Count; i++)
            {
                Assert.Equal(expenses[i].Id, list[i].Id);
                Assert.Equal(expenses[i].Date, list[i].Date);
                Assert.Equal(expenses[i].Amount, list[i].Amount);
                Assert.Equal(expenses[i].Description, list[i].Description);
                Assert.Equal(expenses[i].PaymentStatus, list[i].PaymentStatus);
                Assert.Equal(expenses[i].SubcategoryId, list[i].SubcategoryId);
                Assert.Equal(expenses[i].Observation, list[i].Observation);
                Assert.Equal(expenses[i].DueDate, list[i].DueDate);
            }

            Assert.Equal("Moradia", list[0].SubcategoryName);
            Assert.Equal(string.Empty, list[1].SubcategoryName);

            repoMock.Verify(
                r => r.GetAllAsync(
                    It.IsAny<DateTime?>(),
                    It.IsAny<DateTime?>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task GetAllExpenses_WhenRepositoryReturnsEmptyList_ShouldReturnEmptyResult()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();

            repoMock
                .Setup(r => r.GetAllAsync(
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(Enumerable.Empty<Expense>());

            var useCase = new GetAllExpensesUseCase(repoMock.Object);

            // Act
            var result = await useCase.GetAllExpenses(new FilterDateDto(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllExpenses_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();

            repoMock
                .Setup(r => r.GetAllAsync(
                    It.IsAny<DateTime?>(),
                    It.IsAny<DateTime?>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            var useCase = new GetAllExpensesUseCase(repoMock.Object);

            var filter = new FilterDateDto
            {
                StartDate = DateTime.UtcNow.AddDays(-7),
                EndDate = DateTime.UtcNow
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                useCase.GetAllExpenses(filter, CancellationToken.None));

            repoMock.Verify(
                r => r.GetAllAsync(
                    It.IsAny<DateTime?>(),
                    It.IsAny<DateTime?>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
