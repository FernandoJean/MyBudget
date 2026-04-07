using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Incomes;
using MyBudget.Application.UseCases.Incomes.Exceptions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Incomes
{
    public sealed class DeleteIncomeUseCaseTests
    {
        [Fact]
        public async Task DeleteIncome_ShouldDeleteAndInvalidateCache()
        {
            // Arrange
            var id = Guid.NewGuid();
            var repoMock = new Mock<IIncomeRepository>();
            var cacheMock = new Mock<ICacheService>();
            var deleteCashFlowMock = new Mock<IDeleteCashFlowUseCase>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.DeleteAsync(id, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            deleteCashFlowMock
                .Setup(d => d.DeleteCacheFlow(id, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new DeleteIncomeUseCase(repoMock.Object, cacheMock.Object, deleteCashFlowMock.Object, currentUserServiceMock.Object);

            // Act
            await useCase.DeleteIncome(id, CancellationToken.None);

            repoMock.Verify(r => r.DeleteAsync(id, userId, It.IsAny<CancellationToken>()), Times.Once);
            deleteCashFlowMock.Verify(d => d.DeleteCacheFlow(id, It.IsAny<CancellationToken>()), Times.Once);

            var allKey = string.Format(CacheKeys.IncomeAll, userId);
            var itemKey = string.Format(CacheKeys.IncomeById, id, userId);

            cacheMock.Verify(c => c.Remove(itemKey), Times.Once);
            cacheMock.Verify(c => c.Remove(allKey), Times.Once);
        }

        [Fact]
        public async Task DeleteIncome_WhenNotFound_ThrowsIncomeIdNotFoundException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var repoMock = new Mock<IIncomeRepository>();
            var cacheMock = new Mock<ICacheService>();
            var deleteCashFlowMock = new Mock<IDeleteCashFlowUseCase>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.DeleteAsync(id, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            var useCase = new DeleteIncomeUseCase(repoMock.Object, cacheMock.Object, deleteCashFlowMock.Object, currentUserServiceMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<IncomeIdNotFoundException>(() => useCase.DeleteIncome(id, CancellationToken.None));

            repoMock.Verify(r => r.DeleteAsync(id, userId, It.IsAny<CancellationToken>()), Times.Once);
            deleteCashFlowMock.Verify(d => d.DeleteCacheFlow(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}