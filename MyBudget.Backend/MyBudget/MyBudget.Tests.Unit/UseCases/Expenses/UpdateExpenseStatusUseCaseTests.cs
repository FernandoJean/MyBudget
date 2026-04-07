using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Expenses
{
    public sealed class UpdateExpenseStatusUseCaseTests
    {
        private readonly Mock<IExpenseRepository> _expenseRepositoryMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly Mock<IGetExpenseByIdUseCase> _getExpenseByIdUseCaseMock;
        private readonly Mock<ICreateCashFlowUseCase> _createCashFlowUseCaseMock;
        private readonly Mock<IDeleteCashFlowUseCase> _deleteCashFlowUseCaseMock;
        private readonly Mock<IBalanceService> _balanceServiceMock;
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;

        private readonly UpdateExpenseStatusUseCase _useCase;

        public UpdateExpenseStatusUseCaseTests()
        {
            _expenseRepositoryMock = new Mock<IExpenseRepository>();
            _cacheServiceMock = new Mock<ICacheService>();
            _getExpenseByIdUseCaseMock = new Mock<IGetExpenseByIdUseCase>();
            _createCashFlowUseCaseMock = new Mock<ICreateCashFlowUseCase>();
            _deleteCashFlowUseCaseMock = new Mock<IDeleteCashFlowUseCase>();
            _balanceServiceMock = new Mock<IBalanceService>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _useCase = new UpdateExpenseStatusUseCase(
                _expenseRepositoryMock.Object,
                _cacheServiceMock.Object,
                _getExpenseByIdUseCaseMock.Object,
                _createCashFlowUseCaseMock.Object,
                _deleteCashFlowUseCaseMock.Object,
                _balanceServiceMock.Object,
                _currentUserServiceMock.Object);
        }

        [Fact]
        public async Task UpdateExpenseStatus_WhenUpdatingToPaid_ShouldCreateCashFlowAndInvalidateCache()
        {
            // Arrange
            var expenseId = Guid.NewGuid();
            var expense = new Expense
            {
                Id = expenseId,
                Amount = 100m,
                TransactionDate = DateTime.UtcNow,
                PaymentStatus = PaymentStatus.Unpaid
            };

            var dto = new UpdateStatusRequestDto
            {
                PaymentStatus = PaymentStatus.Paid
            };

            _getExpenseByIdUseCaseMock
                .Setup(u => u.GetExpensesById(expenseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expense);

            var userId = Guid.NewGuid();

            _currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            _expenseRepositoryMock
            .Setup(r => r.UpdateExpenseStatusAsync(
                expenseId,
                userId,
                PaymentStatus.Paid,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

            _balanceServiceMock
                .Setup(b => b.ValidateSufficientBalance(expense.Amount, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _balanceServiceMock
                .Setup(b => b.CalculateBalanceAfterDebit(expense.Amount, It.IsAny<CancellationToken>()))
                .ReturnsAsync(900m);

            // Act
            await _useCase.UpdateExpenseStatus(expenseId, dto, CancellationToken.None);

            // Assert
            _createCashFlowUseCaseMock.Verify(
                c => c.CreateCashFlow(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()),
                Times.Once);

            var itemKey = string.Format(CacheKeys.ExpenseById, expenseId, userId);
            _cacheServiceMock.Verify(c => c.Remove(itemKey), Times.Once);
            _cacheServiceMock.Verify(c => c.Remove(string.Format(CacheKeys.ExpenseAll, userId)), Times.Once);
        }

        [Fact]
        public async Task UpdateExpenseStatus_WhenExpenseWasAlreadyPaid_ShouldDeletePreviousCashFlow()
        {
            // Arrange
            var expenseId = Guid.NewGuid();
            var expense = new Expense
            {
                Id = expenseId,
                Amount = 50m,
                TransactionDate = DateTime.UtcNow,
                PaymentStatus = PaymentStatus.Paid
            };

            var dto = new UpdateStatusRequestDto
            {
                PaymentStatus = PaymentStatus.Unpaid
            };

            _getExpenseByIdUseCaseMock
                .Setup(u => u.GetExpensesById(expenseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expense);

            var userId = Guid.NewGuid();

            _currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            _expenseRepositoryMock
               .Setup(r => r.UpdateExpenseStatusAsync(
                   expenseId,
                   userId,
                   PaymentStatus.Unpaid,
                   It.IsAny<CancellationToken>()))
               .ReturnsAsync(1);

            // Act
            await _useCase.UpdateExpenseStatus(expenseId, dto, CancellationToken.None);

            // Assert
            _deleteCashFlowUseCaseMock.Verify(
                d => d.DeleteCacheFlow(expenseId, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task UpdateExpenseStatus_WhenExpenseDoesNotExist_ShouldThrowExpenseIdNotFoundException()
        {
            // Arrange
            var expenseId = Guid.NewGuid();

            var dto = new UpdateStatusRequestDto
            {
                PaymentStatus = PaymentStatus.Paid
            };

            _getExpenseByIdUseCaseMock
                .Setup(u => u.GetExpensesById(expenseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Expense { Id = expenseId, Amount = 100m });

            var userId = Guid.NewGuid();

            _currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            _expenseRepositoryMock
            .Setup(r => r.UpdateExpenseStatusAsync(
                expenseId,
                userId,
                PaymentStatus.Paid,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

            // Act & Assert
            await Assert.ThrowsAsync<ExpenseIdNotFoundException>(() =>
                _useCase.UpdateExpenseStatus(expenseId, dto, CancellationToken.None));
        }

        [Fact]
        public async Task UpdateExpenseStatus_WhenUpdatingToUnpaid_ShouldNotCreateCashFlow()
        {
            // Arrange
            var expenseId = Guid.NewGuid();
            var expense = new Expense
            {
                Id = expenseId,
                Amount = 100m,
                PaymentStatus = PaymentStatus.Paid
            };

            var dto = new UpdateStatusRequestDto
            {
                PaymentStatus = PaymentStatus.Unpaid
            };

            _getExpenseByIdUseCaseMock
                .Setup(u => u.GetExpensesById(expenseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expense);

            var userId = Guid.NewGuid();

            _currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            _expenseRepositoryMock
            .Setup(r => r.UpdateExpenseStatusAsync(
                expenseId,
                userId,
                PaymentStatus.Unpaid,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

            // Act
            await _useCase.UpdateExpenseStatus(expenseId, dto, CancellationToken.None);

            // Assert
            _createCashFlowUseCaseMock.Verify(
                c => c.CreateCashFlow(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}