using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Incomes;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Incomes
{
    public sealed class CreateIncomeUseCaseTests
    {
        [Fact]
        public async Task CreateIncome_ShouldAddIncome_CreateCashFlow_AndInvalidateCache()
        {
            // Arrange
            var repoMock = new Mock<IIncomeRepository>();
            var cacheMock = new Mock<ICacheService>();
            var cashFlowUseCaseMock = new Mock<ICreateCashFlowUseCase>();
            var balanceServiceMock = new Mock<IBalanceService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<Income>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            const decimal expectedNewBalance = 1234.56m;
            balanceServiceMock
                .Setup(b => b.CalculateBalanceAfterCredit(It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedNewBalance);

            cashFlowUseCaseMock
                .Setup(c => c.CreateCashFlow(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new CreateIncomeUseCase(
                repoMock.Object,
                cacheMock.Object,
                cashFlowUseCaseMock.Object,
                balanceServiceMock.Object,
                currentUserServiceMock.Object);

            var dto = new CreateIncomeRequestDto
            {
                TransactionDate = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                Description = "Freelance",
                Amount = 500m
            };

            // Act
            var result = await useCase.CreateIncome(dto, CancellationToken.None);

            // Assert - returned dto
            Assert.NotNull(result);
            Assert.Equal(dto.TransactionDate, result.TransactionDate);
            Assert.Equal(dto.Description, result.Description);
            Assert.Equal(dto.Amount, result.Amount);
            Assert.NotEqual(Guid.Empty, result.Id);

            repoMock.Verify(r => r.AddAsync(
                It.Is<Income>(inc =>
                    inc.Id == result.Id &&
                    inc.TransactionDate == dto.TransactionDate &&
                    inc.Description == dto.Description &&
                    inc.Amount == dto.Amount),
                It.IsAny<CancellationToken>()),
                Times.Once);

            balanceServiceMock.Verify(b => b.CalculateBalanceAfterCredit(dto.Amount, It.IsAny<CancellationToken>()), Times.Once);

            cashFlowUseCaseMock.Verify(c => c.CreateCashFlow(
                It.Is<CashFlow>(cf =>
                    cf.ReferenceId == result.Id &&
                    cf.Amount == dto.Amount &&
                    cf.TransactionDate == dto.TransactionDate &&
                    cf.BalanceAfter == expectedNewBalance),
                It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(c => c.Remove(string.Format(CacheKeys.IncomeAll, userId)), Times.Once);
        }

        [Fact]
        public async Task CreateIncome_WhenRepositoryThrows_ExceptionIsPropagated_AndNoSideEffects()
        {
            // Arrange
            var repoMock = new Mock<IIncomeRepository>();
            var cacheMock = new Mock<ICacheService>();
            var cashFlowUseCaseMock = new Mock<ICreateCashFlowUseCase>();
            var balanceServiceMock = new Mock<IBalanceService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<Income>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            var useCase = new CreateIncomeUseCase(
                repoMock.Object,
                cacheMock.Object,
                cashFlowUseCaseMock.Object,
                balanceServiceMock.Object,
                currentUserServiceMock.Object);

            var dto = new CreateIncomeRequestDto
            {
                TransactionDate = DateTime.UtcNow,
                Description = "Test",
                Amount = 100m
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => useCase.CreateIncome(dto, CancellationToken.None));

            balanceServiceMock.Verify(b => b.CalculateBalanceAfterCredit(It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Never);
            cashFlowUseCaseMock.Verify(c => c.CreateCashFlow(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()), Times.Never);
            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}