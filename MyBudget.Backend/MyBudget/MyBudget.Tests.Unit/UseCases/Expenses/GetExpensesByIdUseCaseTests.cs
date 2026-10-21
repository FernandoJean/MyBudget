using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Expenses
{
    public sealed class GetExpenseByIdUseCaseTests
    {
        private readonly Mock<IExpenseRepository> _expenseRepositoryMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly GetExpenseByIdUseCase _useCase;
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;

        public GetExpenseByIdUseCaseTests()
        {
            _expenseRepositoryMock = new Mock<IExpenseRepository>();
            _cacheServiceMock = new Mock<ICacheService>();

            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _useCase = new GetExpenseByIdUseCase(
                _expenseRepositoryMock.Object,
                _cacheServiceMock.Object,
                _currentUserServiceMock.Object);
        }

        [Fact]
        public async Task GetExpensesById_WhenExpenseIsInCache_ShouldReturnCachedValue()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();
            var cacheMock = new Mock<ICacheService>();
            var userMock = new Mock<ICurrentUserService>();

            var expenseId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

            var expense = new Expense(
                userId,
                date: DateTime.UtcNow,
                amount: 100,
                description: "Teste",
                paymentStatus: PaymentStatus.Paid,
                paymentMethod: PaymentMethod.Pix,
                subcategoryId: Guid.NewGuid(),
                observation: null,
                dueDate: DateTime.UtcNow
            );

            var cacheKey = string.Format(CacheKeys.ExpenseById, expenseId, userId);

            cacheMock
                .Setup(c => c.Get<Expense>(cacheKey))
                .Returns(expense);

            var useCase = new GetExpenseByIdUseCase(
                repoMock.Object,
                cacheMock.Object,
                userMock.Object);

            // Act
            var result = await useCase.GetExpensesById(expenseId, CancellationToken.None);

            // Assert
            Assert.Equal(expense, result);

            repoMock.Verify(
                r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task GetExpensesById_WhenNotInCache_ShouldFetchFromRepository_AndCache()
        {
            var repoMock = new Mock<IExpenseRepository>();
            var cacheMock = new Mock<ICacheService>();
            var userMock = new Mock<ICurrentUserService>();

            var expenseId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            userMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            var expense = new Expense(
                userId,
                date: DateTime.UtcNow,
                amount: 200,
                description: "Internet",
                paymentStatus: PaymentStatus.Unpaid,
                paymentMethod: PaymentMethod.CreditCard,
                subcategoryId: Guid.NewGuid(),
                observation: null,
                dueDate: DateTime.UtcNow
            );

            var cacheKey = string.Format(CacheKeys.ExpenseById, expenseId, userId);

            cacheMock
                .Setup(c => c.Get<Expense>(cacheKey))
                .Returns((Expense?)null);

            repoMock
                .Setup(r => r.GetByIdAsync(expenseId, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expense);

            var useCase = new GetExpenseByIdUseCase(
                repoMock.Object,
                cacheMock.Object,
                userMock.Object);

            var result = await useCase.GetExpensesById(expenseId, CancellationToken.None);

            Assert.Equal(expense, result);

            repoMock.Verify(
                r => r.GetByIdAsync(expenseId, userId, It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(
                c => c.Set(cacheKey, expense, It.IsAny<TimeSpan?>()),
                Times.Once);
        }

        [Fact]
        public async Task GetExpensesById_WhenExpenseDoesNotExist_ShouldThrowException()
        {
            var repoMock = new Mock<IExpenseRepository>();
            var cacheMock = new Mock<ICacheService>();
            var userMock = new Mock<ICurrentUserService>();

            var expenseId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            userMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            var cacheKey = string.Format(CacheKeys.ExpenseById, expenseId, userId);

            cacheMock
                .Setup(c => c.Get<Expense>(cacheKey))
                .Returns((Expense?)null);

            repoMock
                .Setup(r => r.GetByIdAsync(expenseId, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Expense?)null);

            var useCase = new GetExpenseByIdUseCase(
                repoMock.Object,
                cacheMock.Object,
                userMock.Object);

            await Assert.ThrowsAsync<ExpenseIdNotFoundException>(() =>
                useCase.GetExpensesById(expenseId, CancellationToken.None));
        }

        [Fact]
        public async Task GetExpensesById_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            var expenseId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            _currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            var cacheKey = string.Format(CacheKeys.ExpenseById, expenseId, userId);

            _cacheServiceMock
                .Setup(c => c.Get<Expense>(cacheKey))
                .Returns((Expense?)null);

            _expenseRepositoryMock
                .Setup(r => r.GetByIdAsync(expenseId, userId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _useCase.GetExpensesById(expenseId, CancellationToken.None));
        }
    }
}