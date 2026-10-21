using Moq;
using MyBudget.Application.Services.Interfaces;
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
            var userMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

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
                    userId,
                    date: start.AddDays(1),
                    amount: 100m,
                    description: "Aluguel",
                    paymentStatus: PaymentStatus.Paid,
                    paymentMethod: PaymentMethod.Pix, // <--- Adicionado aqui
                    subcategoryId: Guid.NewGuid(),
                    observation: "Janeiro",
                    dueDate: start.AddDays(5))
                {
                    SubcategoryName = "Moradia"
                },
                new(
                    userId,
                    date: start.AddDays(10),
                    amount: 200m,
                    description: "Energia",
                    paymentStatus: PaymentStatus.Unpaid,
                    paymentMethod: PaymentMethod.CreditCard, // <--- Adicionado aqui
                    subcategoryId: Guid.NewGuid(),
                    observation: null,
                    dueDate: start.AddDays(15))
                {
                    SubcategoryName = null
                }
            };

            repoMock
                .Setup(r => r.GetAllAsync(userId,
                    It.IsAny<DateTime?>(),
                    It.IsAny<DateTime?>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expenses);

            var useCase = new GetAllExpensesUseCase(repoMock.Object, userMock.Object);

            // Act
            var result = await useCase.GetAllExpenses(filter, CancellationToken.None);
            var list = result.ToList();

            // Assert
            Assert.Equal(expenses.Count, list.Count);

            Assert.Equal("Moradia", list[0].SubcategoryName);
            Assert.Equal(PaymentMethod.Pix, list[0].PaymentMethod); // Opcional: validar também o mapeamento
            Assert.Equal(string.Empty, list[1].SubcategoryName);
            Assert.Equal(PaymentMethod.CreditCard, list[1].PaymentMethod); // Opcional: validar também o mapeamento

            repoMock.Verify(
                r => r.GetAllAsync(
                    userId,
                    It.IsAny<DateTime?>(),
                    It.IsAny<DateTime?>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task GetAllExpenses_WhenRepositoryReturnsEmptyList_ShouldReturnEmptyResult()
        {
            var repoMock = new Mock<IExpenseRepository>();
            var userMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.GetAllAsync(
                    userId,
                    It.IsAny<DateTime?>(),
                    It.IsAny<DateTime?>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(Enumerable.Empty<Expense>());

            var useCase = new GetAllExpensesUseCase(repoMock.Object, userMock.Object);

            var result = await useCase.GetAllExpenses(new FilterDateDto(), CancellationToken.None);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllExpenses_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            var repoMock = new Mock<IExpenseRepository>();
            var userMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.GetAllAsync(
                    userId,
                    It.IsAny<DateTime?>(),
                    It.IsAny<DateTime?>(),
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            var useCase = new GetAllExpensesUseCase(repoMock.Object, userMock.Object);

            var filter = new FilterDateDto
            {
                StartDate = DateTime.UtcNow.AddDays(-7),
                EndDate = DateTime.UtcNow
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                useCase.GetAllExpenses(filter, CancellationToken.None));
        }
    }
}