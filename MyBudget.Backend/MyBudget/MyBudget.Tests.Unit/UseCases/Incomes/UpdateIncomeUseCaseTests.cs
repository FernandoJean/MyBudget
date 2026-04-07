using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Incomes;
using MyBudget.Application.UseCases.Incomes.Exceptions;
using MyBudget.Domain.Dtos.Income;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Incomes
{
    public sealed class UpdateIncomeUseCaseTests
    {
        [Fact]
        public async Task UpdateIncome_WhenIncomeExists_ShouldUpdateCashFlowAndInvalidateCache()
        {
            // Arrange
            var repoMock = new Mock<IIncomeRepository>();
            var cacheMock = new Mock<ICacheService>();
            var updateCashFlowUseCaseMock = new Mock<IUpdateCashFlowUseCase>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var incomeId = Guid.NewGuid();

            var dto = new UpdateIncomeRequestDto
            {
                Amount = 1500m,
                TransactionDate = DateTime.UtcNow,
                Description = "Updated income"
            };

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock.Setup(r => r.UpdateAsync(incomeId, userId, dto, It.IsAny<CancellationToken>())).ReturnsAsync(1);

            var useCase = new UpdateIncomeUseCase(
                repoMock.Object,
                cacheMock.Object,
                updateCashFlowUseCaseMock.Object,
                currentUserServiceMock.Object
            );

            // Act
            await useCase.UpdateIncome(incomeId, dto, CancellationToken.None);

            // Assert
            repoMock.Verify(r => r.UpdateAsync(incomeId, userId, dto, It.IsAny<CancellationToken>()), Times.Once);

            updateCashFlowUseCaseMock.Verify(u => u.UpdateCashFlow(incomeId, dto.Amount, dto.TransactionDate, It.IsAny<CancellationToken>()), Times.Once);

            var itemKey = string.Format(CacheKeys.IncomeById, incomeId, userId);
            cacheMock.Verify(c => c.Remove(itemKey), Times.Once);
            cacheMock.Verify(c => c.Remove(string.Format(CacheKeys.IncomeAll, userId)), Times.Once);
        }

        [Fact]
        public async Task UpdateIncome_WhenIncomeDoesNotExist_ShouldThrowException()
        {
            // Arrange
            var repoMock = new Mock<IIncomeRepository>();
            var cacheMock = new Mock<ICacheService>();
            var updateCashFlowUseCaseMock = new Mock<IUpdateCashFlowUseCase>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var incomeId = Guid.NewGuid();

            var dto = new UpdateIncomeRequestDto
            {
                Amount = 500m,
                TransactionDate = DateTime.UtcNow,
                Description = "Non existing income"
            };

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock.Setup(r => r.UpdateAsync(incomeId, userId, dto, It.IsAny<CancellationToken>())).ReturnsAsync(0);

            var useCase = new UpdateIncomeUseCase(
                repoMock.Object,
                cacheMock.Object,
                updateCashFlowUseCaseMock.Object,
                currentUserServiceMock.Object
            );

            // Act & Assert
            await Assert.ThrowsAsync<IncomeIdNotFoundException>(() => useCase.UpdateIncome(incomeId, dto, CancellationToken.None));

            repoMock.Verify(r => r.UpdateAsync(incomeId, userId, dto, It.IsAny<CancellationToken>()), Times.Once);

            updateCashFlowUseCaseMock.Verify(u => u.UpdateCashFlow(It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);

            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}