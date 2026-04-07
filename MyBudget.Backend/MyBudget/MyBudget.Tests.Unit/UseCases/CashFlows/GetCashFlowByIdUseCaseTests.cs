using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows;
using MyBudget.Application.UseCases.CashFlows.Exceptions;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.CashFlows
{
    public sealed class GetCashFlowByIdUseCaseTests
    {
        private readonly Mock<ICashFlowRepository> _cashFlowRepositoryMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly GetCashFlowByIdUseCase _useCase;
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;
        private readonly Guid _userId = Guid.NewGuid();

        public GetCashFlowByIdUseCaseTests()
        {
            _cashFlowRepositoryMock = new Mock<ICashFlowRepository>();
            _cacheServiceMock = new Mock<ICacheService>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _currentUserServiceMock
                .Setup(s => s.GetUserId())
                .Returns(_userId);

            _useCase = new GetCashFlowByIdUseCase(
                _cashFlowRepositoryMock.Object,
                _cacheServiceMock.Object, _currentUserServiceMock.Object);
        }

        [Fact]
        public async Task GetCashFlowById_WhenExistsInCache_ReturnsCachedAndDoesNotCallRepository()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.CashFlowById, id, _userId);

            var cachedCashFlow = new CashFlow(
                _userId,
                id,
                FlowType.Income,
                DateTime.UtcNow,
                1000,
                1000);

            _cacheServiceMock
                .Setup(c => c.Get<CashFlow>(cacheKey))
                .Returns(cachedCashFlow);

            // Act
            var result = await _useCase.GetCashFlowById(id, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Same(cachedCashFlow, result);

            _cashFlowRepositoryMock.Verify(
                r => r.GetCashFlowByIdAsync(_userId, It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _cacheServiceMock.Verify(
                c => c.Set(It.IsAny<string>(), It.IsAny<CashFlow>(), It.IsAny<TimeSpan?>()),
                Times.Never);
        }

        [Fact]
        public async Task GetCashFlowById_WhenNotInCache_FetchesFromRepository_StoresInCache_AndReturns()
        {
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.CashFlowById, id, _userId);

            var cashFlowFromDb = new CashFlow(
                _userId,
                id,
                FlowType.Expense,
                DateTime.UtcNow,
                300,
                700);

            _cacheServiceMock
                .Setup(c => c.Get<CashFlow>(cacheKey))
                .Returns((CashFlow?)null);

            _cashFlowRepositoryMock
                .Setup(r => r.GetCashFlowByIdAsync(id, _userId, ctx))
                .ReturnsAsync(cashFlowFromDb);

            var result = await _useCase.GetCashFlowById(id, ctx);

            Assert.NotNull(result);
            Assert.Same(cashFlowFromDb, result);

            _cashFlowRepositoryMock.Verify(
                r => r.GetCashFlowByIdAsync(id, _userId, ctx),
                Times.Once);

            _cacheServiceMock.Verify(
                c => c.Set(cacheKey, cashFlowFromDb, It.IsAny<TimeSpan?>()),
                Times.Once);
        }

        [Fact]
        public async Task GetCashFlowById_WhenNotFound_ThrowsCashFlowIdNotFoundException()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.CashFlowById, id, _userId);

            _cacheServiceMock
                .Setup(c => c.Get<CashFlow>(cacheKey))
                .Returns((CashFlow?)null);

            _cashFlowRepositoryMock
                .Setup(r => r.GetCashFlowByIdAsync(id, _userId, ctx))
                .ReturnsAsync((CashFlow?)null);

            // Act & Assert
            await Assert.ThrowsAsync<CashFlowIdNotFoundException>(() =>
                _useCase.GetCashFlowById(id, ctx));

            _cacheServiceMock.Verify(
                c => c.Set(It.IsAny<string>(), It.IsAny<CashFlow>(), It.IsAny<TimeSpan?>()),
                Times.Never);
        }
    }
}