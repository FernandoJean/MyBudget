using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Expenses
{
    public sealed class CreateExpenseUseCaseTests
    {
        [Fact]
        public async Task CreateExpense_WhenPaid_ShouldValidateBalance_AddExpense_CreateCashFlow_AndInvalidateCache()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();
            var cacheMock = new Mock<ICacheService>();
            var cashFlowUseCaseMock = new Mock<ICreateCashFlowUseCase>();
            var balanceServiceMock = new Mock<IBalanceService>();
            var userMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            balanceServiceMock
                .Setup(b => b.ValidateSufficientBalance(It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            const decimal expectedNewBalance = 900m;

            balanceServiceMock
                .Setup(b => b.CalculateBalanceAfterDebit(It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedNewBalance);

            cashFlowUseCaseMock
                .Setup(c => c.CreateCashFlow(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new CreateExpenseUseCase(
                repoMock.Object,
                cacheMock.Object,
                cashFlowUseCaseMock.Object,
                balanceServiceMock.Object,
                userMock.Object);

            var dto = new CreateExpenseRequestDto
            {
                TransactionDate = new DateTime(2025, 1, 10),
                Amount = 100m,
                Description = "Aluguel",
                PaymentStatus = PaymentStatus.Paid,
                SubCategoryId = Guid.NewGuid(),
                Observation = "Janeiro",
                DueDate = new DateTime(2025, 1, 15)
            };

            var cacheKey = string.Format(CacheKeys.ExpenseAll, userId);

            // Act
            var result = await useCase.CreateExpense(dto, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);

            balanceServiceMock.Verify(
                b => b.ValidateSufficientBalance(dto.Amount, It.IsAny<CancellationToken>()),
                Times.Once);

            repoMock.Verify(r => r.AddAsync(
                It.Is<Expense>(e =>
                    e.Id == result.Id &&
                    e.UserId == userId &&
                    e.TransactionDate == dto.TransactionDate &&
                    e.Amount == dto.Amount &&
                    e.Description == dto.Description &&
                    e.PaymentStatus == dto.PaymentStatus),
                It.IsAny<CancellationToken>()),
                Times.Once);

            balanceServiceMock.Verify(
                b => b.CalculateBalanceAfterDebit(dto.Amount, It.IsAny<CancellationToken>()),
                Times.Once);

            cashFlowUseCaseMock.Verify(c => c.CreateCashFlow(
                It.Is<CashFlow>(cf =>
                    cf.ReferenceId == result.Id &&
                    cf.FlowType == FlowType.Expense &&
                    cf.Amount == dto.Amount &&
                    cf.TransactionDate == dto.TransactionDate &&
                    cf.BalanceAfter == expectedNewBalance),
                It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(c => c.Remove(cacheKey), Times.Once);
        }

        [Fact]
        public async Task CreateExpense_WhenNotPaid_ShouldAddExpense_AndInvalidateCache_WithoutCashFlow()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();
            var cacheMock = new Mock<ICacheService>();
            var cashFlowUseCaseMock = new Mock<ICreateCashFlowUseCase>();
            var balanceServiceMock = new Mock<IBalanceService>();

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var userMock = new Mock<ICurrentUserService>();
            var userId = Guid.NewGuid();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

            var useCase = new CreateExpenseUseCase(
                repoMock.Object,
                cacheMock.Object,
                cashFlowUseCaseMock.Object,
                balanceServiceMock.Object,
                userMock.Object);

            var cacheKey = string.Format(CacheKeys.ExpenseAll, userId);

            var dto = new CreateExpenseRequestDto
            {
                TransactionDate = DateTime.UtcNow,
                Amount = 200m,
                Description = "Conta de luz",
                PaymentStatus = PaymentStatus.Unpaid,
                SubCategoryId = Guid.NewGuid(),
                Observation = null,
                DueDate = DateTime.UtcNow.AddDays(10)
            };

            // Act
            var result = await useCase.CreateExpense(dto, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);

            repoMock.Verify(r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()), Times.Once);

            balanceServiceMock.Verify(
                b => b.ValidateSufficientBalance(It.IsAny<decimal>(), It.IsAny<CancellationToken>()),
                Times.Never);

            balanceServiceMock.Verify(
                b => b.CalculateBalanceAfterDebit(It.IsAny<decimal>(), It.IsAny<CancellationToken>()),
                Times.Never);

            cashFlowUseCaseMock.Verify(
                c => c.CreateCashFlow(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()),
                Times.Never);

            cacheMock.Verify(c => c.Remove(cacheKey), Times.Once);
        }

        [Fact]
        public async Task CreateExpense_WhenRepositoryThrows_ExceptionIsPropagated_AndNoSideEffects()
        {
            // Arrange
            var repoMock = new Mock<IExpenseRepository>();
            var cacheMock = new Mock<ICacheService>();
            var cashFlowUseCaseMock = new Mock<ICreateCashFlowUseCase>();
            var balanceServiceMock = new Mock<IBalanceService>();

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            var userMock = new Mock<ICurrentUserService>();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(Guid.NewGuid());

            var useCase = new CreateExpenseUseCase(
                repoMock.Object,
                cacheMock.Object,
                cashFlowUseCaseMock.Object,
                balanceServiceMock.Object,
                userMock.Object);

            var dto = new CreateExpenseRequestDto
            {
                TransactionDate = DateTime.UtcNow,
                Amount = 50m,
                Description = "Erro",
                PaymentStatus = PaymentStatus.Paid,
                SubCategoryId = Guid.NewGuid()
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                useCase.CreateExpense(dto, CancellationToken.None));

            balanceServiceMock.Verify(
                b => b.ValidateSufficientBalance(It.IsAny<decimal>(), It.IsAny<CancellationToken>()),
                Times.Once);

            balanceServiceMock.Verify(
                b => b.CalculateBalanceAfterDebit(It.IsAny<decimal>(), It.IsAny<CancellationToken>()),
                Times.Never);

            cashFlowUseCaseMock.Verify(
                c => c.CreateCashFlow(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()),
                Times.Never);

            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}