using Moq;
using MyBudget.Application.Services.Interfaces;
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
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;
        private readonly Guid _userId = Guid.NewGuid();

        public GetBalanceUseCaseTests()
        {
            _cashFlowRepositoryMock = new Mock<ICashFlowRepository>();
            _cacheServiceMock = new Mock<ICacheService>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _currentUserServiceMock
                .Setup(s => s.GetUserId())
                .Returns(_userId);

            _useCase = new GetBalanceUseCase(_cashFlowRepositoryMock.Object, _cacheServiceMock.Object, _currentUserServiceMock.Object);
        }

        [Fact]
        public async Task GetBalance_WhenValueIsInCache_ReturnsCachedValue()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var cachedBalance = 1500m;
            var expectedCacheKey = string.Format(CacheKeys.CashFlowAll, _userId);

            _cacheServiceMock
                .Setup(c => c.Get<decimal?>(expectedCacheKey))
                .Returns(cachedBalance);

            // Act
            var result = await _useCase.GetBalance(ctx);

            // Assert
            Assert.Equal(cachedBalance, result);

            _cashFlowRepositoryMock.Verify(
                r => r.GetBalanceAsync(_userId, It.IsAny<CancellationToken>()),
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
            var expectedCacheKey = string.Format(CacheKeys.CashFlowAll, _userId);

            _cacheServiceMock
                .Setup(c => c.Get<decimal?>(expectedCacheKey))
                .Returns((decimal?)null);

            _cashFlowRepositoryMock
                .Setup(r => r.GetBalanceAsync(_userId, ctx))
                .ReturnsAsync(balanceFromDb);

            // Act
            var result = await _useCase.GetBalance(ctx);

            // Assert
            Assert.Equal(balanceFromDb, result);

            _cashFlowRepositoryMock.Verify(
                r => r.GetBalanceAsync(_userId, ctx),
                Times.Once);

            _cacheServiceMock.Verify(
                c => c.Set(
                    expectedCacheKey,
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
                .Setup(c => c.Get<decimal?>(CacheKeys.CashFlowAll))
                .Returns((decimal?)null);

            _cashFlowRepositoryMock
                .Setup(r => r.GetBalanceAsync(_userId, ctx))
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