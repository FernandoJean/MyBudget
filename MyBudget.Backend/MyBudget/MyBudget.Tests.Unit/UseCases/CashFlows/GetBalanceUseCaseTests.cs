using Moq;
using MyBudget.Application.UseCases.CashFlows;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.CashFlows
{
    public sealed class GetBalanceUseCaseTests
    {
        private readonly Mock<ICashFlowRepository> _cashFlowRepositoryMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly GetBalanceUseCase _useCase;

        public GetBalanceUseCaseTests()
        {
            _cashFlowRepositoryMock = new Mock<ICashFlowRepository>();
            _cacheServiceMock = new Mock<ICacheService>();

            _useCase = new GetBalanceUseCase(_cashFlowRepositoryMock.Object, _cacheServiceMock.Object);
        }

        [Fact]
        public async Task GetBalance_WhenValueIsInCache_ReturnsCachedValue()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var cachedBalance = 1500m;

            _cacheServiceMock
                .Setup(c => c.Get<decimal?>(CacheKeys.CashFlow))
                .Returns(cachedBalance);

            // Act
            var result = await _useCase.GetBalance(ctx);

            // Assert
            Assert.Equal(cachedBalance, result);

            _cashFlowRepositoryMock.Verify(
                r => r.GetBalanceAsync(It.IsAny<CancellationToken>()),
                Times.Never);

            _cacheServiceMock.Verify(
                c => c.Set(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<TimeSpan?>()),
                Times.Never);
        }

        [Fact]
        public async Task GetBalance_WhenCacheIsEmpty_GetsFromRepository_SetsCache_AndReturnsValue()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var balanceFromDb = 3200m;

            _cacheServiceMock
                .Setup(c => c.Get<decimal?>(CacheKeys.CashFlow))
                .Returns((decimal?)null);

            _cashFlowRepositoryMock
                .Setup(r => r.GetBalanceAsync(ctx))
                .ReturnsAsync(balanceFromDb);

            // Act
            var result = await _useCase.GetBalance(ctx);

            // Assert
            Assert.Equal(balanceFromDb, result);

            _cashFlowRepositoryMock.Verify(
                r => r.GetBalanceAsync(ctx),
                Times.Once);

            _cacheServiceMock.Verify(
            c => c.Set(
                CacheKeys.CashFlow,
                balanceFromDb,
                It.IsAny<TimeSpan?>()),
            Times.Once);
        }

        [Fact]
        public async Task GetBalance_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            var ctx = CancellationToken.None;

            _cacheServiceMock
                .Setup(c => c.Get<decimal?>(CacheKeys.CashFlow))
                .Returns((decimal?)null);

            _cashFlowRepositoryMock
                .Setup(r => r.GetBalanceAsync(ctx))
                .ThrowsAsync(new InvalidOperationException("db error"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _useCase.GetBalance(ctx));

            _cacheServiceMock.Verify(
                c => c.Set(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<TimeSpan?>()),
                Times.Never);
        }
    }
}
