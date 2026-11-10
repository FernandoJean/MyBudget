using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Application.UseCases.Expenses.Exceptions;
using MyBudget.Application.UseCases.Expenses.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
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
            var userMock = new Mock<ICurrentUserService>();
            var getExpenseByIdUseCaseMock = new Mock<IGetExpenseByIdUseCase>();

            var expenseId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

            var existingExpense = new Expense
            {
                Id = expenseId,
                UserId = userId,
                PaymentStatus = PaymentStatus.Paid,
                Amount = 100m,
                Description = "Teste"
            };

            getExpenseByIdUseCaseMock
                .Setup(g => g.GetExpensesById(expenseId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingExpense);

            repoMock
                .Setup(r => r.DeleteAsync(expenseId, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            deleteCashFlowUseCaseMock
                .Setup(c => c.DeleteCacheFlow(expenseId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new DeleteExpenseUseCase(
                repoMock.Object,
                cacheMock.Object,
                deleteCashFlowUseCaseMock.Object,
                userMock.Object,
                getExpenseByIdUseCaseMock.Object);

            var allKey = string.Format(CacheKeys.ExpenseAll, userId);
            var itemKey = string.Format(CacheKeys.ExpenseById, expenseId, userId);

            // Act
            await useCase.DeleteExpense(expenseId, CancellationToken.None);

            // Assert
            repoMock.Verify(
                r => r.DeleteAsync(expenseId, userId, It.IsAny<CancellationToken>()),
                Times.Once);

            deleteCashFlowUseCaseMock.Verify(
                c => c.DeleteCacheFlow(expenseId, It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(c => c.Remove(allKey), Times.Once);
            cacheMock.Verify(c => c.Remove(itemKey), Times.Once);
        }

        [Fact]
        public async Task DeleteExpense_WhenExpenseDoesNotExist_ShouldThrowException_AndNoSideEffects()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();
            var cacheMock = new Mock<ICacheService>();
            var deleteCashFlowUseCaseMock = new Mock<IDeleteCashFlowUseCase>();
            var userMock = new Mock<ICurrentUserService>();
            var getExpenseByIdUseCaseMock = new Mock<IGetExpenseByIdUseCase>();

            var expenseId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.DeleteAsync(expenseId, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            var useCase = new DeleteExpenseUseCase(
                repoMock.Object,
                cacheMock.Object,
                deleteCashFlowUseCaseMock.Object,
                userMock.Object,
                getExpenseByIdUseCaseMock.Object);

            // Act + Assert
            await Assert.ThrowsAsync<ExpenseIdNotFoundException>(() =>
                useCase.DeleteExpense(expenseId, CancellationToken.None));

            deleteCashFlowUseCaseMock.Verify(
                c => c.DeleteCacheFlow(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                Times.Never);

            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}