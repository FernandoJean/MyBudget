using Moq;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Domain.Entities;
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

        public GetExpenseByIdUseCaseTests()
        {
            _expenseRepositoryMock = new Mock<IExpenseRepository>();
            _cacheServiceMock = new Mock<ICacheService>();

            _useCase = new GetExpenseByIdUseCase(_expenseRepositoryMock.Object, _cacheServiceMock.Object);
        }

        [Fact]
        public async Task GetExpensesById_WhenExpenseExistsInCache_ReturnsCachedExpense()
        {
            // Arrange
            var expenseId = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.ExpenseKey, expenseId);

            var cachedExpense = new Expense
            {
                Id = expenseId
            };

            _cacheServiceMock
                .Setup(c => c.Get<Expense>(cacheKey))
                .Returns(cachedExpense);

            // Act
            var result = await _useCase.GetExpensesById(expenseId, CancellationToken.None);

            // Assert
            Assert.Equal(cachedExpense, result);

            _expenseRepositoryMock.Verify(
                r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _cacheServiceMock.Verify(
                c => c.Set(It.IsAny<string>(), It.IsAny<Expense>(), It.IsAny<TimeSpan?>()),
                Times.Never);
        }

        [Fact]
        public async Task GetExpensesById_WhenNotInCache_FetchesFromRepository_StoresInCache_AndReturnsExpense()
        {
            // Arrange
            var expenseId = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.ExpenseKey, expenseId);

            var expenseFromRepo = new Expense
            {
                Id = expenseId
            };

            _cacheServiceMock
                .Setup(c => c.Get<Expense>(cacheKey))
                .Returns((Expense?)null);

            _expenseRepositoryMock
                .Setup(r => r.GetByIdAsync(expenseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expenseFromRepo);

            // Act
            var result = await _useCase.GetExpensesById(expenseId, CancellationToken.None);

            // Assert
            Assert.Equal(expenseFromRepo, result);

            _expenseRepositoryMock.Verify(
                r => r.GetByIdAsync(expenseId, It.IsAny<CancellationToken>()),
                Times.Once);

            _cacheServiceMock.Verify(
                c => c.Set(cacheKey, expenseFromRepo, It.IsAny<TimeSpan?>()),
                Times.Once);
        }

        [Fact]
        public async Task GetExpensesById_WhenExpenseDoesNotExist_ThrowsExpenseIdNotFoundException()
        {
            // Arrange
            var expenseId = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.ExpenseKey, expenseId);

            _cacheServiceMock
                .Setup(c => c.Get<Expense>(cacheKey))
                .Returns((Expense?)null);

            _expenseRepositoryMock
                .Setup(r => r.GetByIdAsync(expenseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Expense?)null);

            // Act & Assert
            await Assert.ThrowsAsync<ExpenseIdNotFoundException>(() =>
                _useCase.GetExpensesById(expenseId, CancellationToken.None));

            _expenseRepositoryMock.Verify(
                r => r.GetByIdAsync(expenseId, It.IsAny<CancellationToken>()),
                Times.Once);

            _cacheServiceMock.Verify(
                c => c.Set(It.IsAny<string>(), It.IsAny<Expense>(), It.IsAny<TimeSpan?>()),
                Times.Never);
        }

        [Fact]
        public async Task GetExpensesById_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            var expenseId = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.ExpenseKey, expenseId);

            _cacheServiceMock
                .Setup(c => c.Get<Expense>(cacheKey))
                .Returns((Expense?)null);

            _expenseRepositoryMock
                .Setup(r => r.GetByIdAsync(expenseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _useCase.GetExpensesById(expenseId, CancellationToken.None));
        }
    }
}
