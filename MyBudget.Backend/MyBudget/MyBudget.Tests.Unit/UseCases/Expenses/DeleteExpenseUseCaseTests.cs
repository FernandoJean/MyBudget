using Moq;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Expenses
{
    public sealed class DeleteExpenseUseCaseTests
    {
        [Fact]
        public async Task DeleteExpense_WhenExpenseExists_ShouldDeleteExpense_DeleteCashFlow_AndInvalidateCache()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();
            var cacheMock = new Mock<ICacheService>();
            var deleteCashFlowUseCaseMock = new Mock<IDeleteCashFlowUseCase>();

            var expenseId = Guid.NewGuid();

            repoMock
                .Setup(r => r.DeleteAsync(expenseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            deleteCashFlowUseCaseMock
                .Setup(c => c.DeleteCacheFlow(expenseId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new DeleteExpenseUseCase(
                repoMock.Object,
                cacheMock.Object,
                deleteCashFlowUseCaseMock.Object);

            // Act
            await useCase.DeleteExpense(expenseId, CancellationToken.None);

            // Assert
            repoMock.Verify(
                r => r.DeleteAsync(expenseId, It.IsAny<CancellationToken>()),
                Times.Once);

            deleteCashFlowUseCaseMock.Verify(
                c => c.DeleteCacheFlow(expenseId, It.IsAny<CancellationToken>()),
                Times.Once);

            var itemKey = string.Format(CacheKeys.ExpenseKey, expenseId);
            cacheMock.Verify(c => c.Remove(itemKey), Times.Once);
            cacheMock.Verify(c => c.Remove(CacheKeys.Expense), Times.Once);
        }

        [Fact]
        public async Task DeleteExpense_WhenExpenseDoesNotExist_ShouldThrowException_AndNoSideEffects()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();
            var cacheMock = new Mock<ICacheService>();
            var deleteCashFlowUseCaseMock = new Mock<IDeleteCashFlowUseCase>();

            var expenseId = Guid.NewGuid();

            repoMock
                .Setup(r => r.DeleteAsync(expenseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            var useCase = new DeleteExpenseUseCase(
                repoMock.Object,
                cacheMock.Object,
                deleteCashFlowUseCaseMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<ExpenseIdNotFoundException>(() =>
                useCase.DeleteExpense(expenseId, CancellationToken.None));

            deleteCashFlowUseCaseMock.Verify(
                c => c.DeleteCacheFlow(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                Times.Never);

            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}
