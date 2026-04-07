using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows;
using MyBudget.Application.UseCases.CashFlows.Exceptions;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.CashFlows
{
    public sealed class DeleteCashFlowUseCaseTests
    {
        private readonly Mock<ICashFlowRepository> _cashFlowRepositoryMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly Mock<IGetCashFlowByIdUseCase> _getCashFlowByIdUseCaseMock;
        private readonly DeleteCashFlowUseCase _useCase;
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;
        private readonly Guid _userId = Guid.NewGuid();

        public DeleteCashFlowUseCaseTests()
        {
            _cashFlowRepositoryMock = new Mock<ICashFlowRepository>();
            _cacheServiceMock = new Mock<ICacheService>();
            _getCashFlowByIdUseCaseMock = new Mock<IGetCashFlowByIdUseCase>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _currentUserServiceMock
                .Setup(s => s.GetUserId())
                .Returns(_userId);

            _useCase = new DeleteCashFlowUseCase(
                _cashFlowRepositoryMock.Object,
                _cacheServiceMock.Object,
                _getCashFlowByIdUseCaseMock.Object,
                _currentUserServiceMock.Object);
        }

        [Fact]
        public async Task DeleteCashFlow_WhenCashFlowExists_Deletes_UpdatesBalances_AndInvalidatesCache()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var date = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc);

            var cashFlow = new CashFlow(
                _userId,
                id,
                FlowType.Income,
                date,
                100,
                1000);

            var affectedCashFlows = new List<CashFlow>
            {
                new(_userId, Guid.NewGuid(), FlowType.Expense, date.AddDays(1), 50, 950),
                new(_userId, Guid.NewGuid(), FlowType.Income, date.AddDays(2), 200, 1150)
            };

            _getCashFlowByIdUseCaseMock
                .Setup(g => g.GetCashFlowById(id, ctx))
                .ReturnsAsync(cashFlow);

            _cashFlowRepositoryMock
                .Setup(r => r.DeleteAsync(id, _userId, ctx))
                .ReturnsAsync(1);

            _cashFlowRepositoryMock
                .Setup(r => r.GetCashFlowsAfterAsync(_userId, date, ctx))
                .ReturnsAsync(affectedCashFlows);

            _cashFlowRepositoryMock
                .Setup(r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), ctx))
                .ReturnsAsync(1);

            // Act
            await _useCase.DeleteCacheFlow(id, ctx);

            // Assert
            _cashFlowRepositoryMock.Verify(
                r => r.DeleteAsync(id, _userId, ctx),
                Times.Once);

            _cashFlowRepositoryMock.Verify(
                r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), ctx),
                Times.Exactly(affectedCashFlows.Count));

            var itemKey = string.Format(CacheKeys.CashFlowById, id, _userId);
            _cacheServiceMock.Verify(c => c.Remove(itemKey), Times.Once);
            _cacheServiceMock.Verify(c => c.Remove(string.Format(CacheKeys.CashFlowAll, _userId)), Times.Once);
        }

        [Fact]
        public async Task DeleteCashFlow_WhenDeleteReturnsZero_ThrowsException()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var date = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc);

            var cashFlow = new CashFlow(
                _userId,
                id,
                FlowType.Expense,
                date,
                200,
                800);

            _getCashFlowByIdUseCaseMock
                .Setup(g => g.GetCashFlowById(id, ctx))
                .ReturnsAsync(cashFlow);

            _cashFlowRepositoryMock
                .Setup(r => r.DeleteAsync(id, _userId, ctx))
                .ReturnsAsync(0);

            // Act & Assert
            await Assert.ThrowsAsync<CashFlowIdNotFoundException>(() =>
                _useCase.DeleteCacheFlow(id, ctx));

            _cashFlowRepositoryMock.Verify(
                r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _cacheServiceMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task DeleteCashFlow_WhenNoAffectedCashFlows_DeletesAndInvalidatesCache()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var date = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc);

            var cashFlow = new CashFlow(
                _userId,
                id,
                FlowType.Expense,
                date,
                300,
                700);

            _getCashFlowByIdUseCaseMock
                .Setup(g => g.GetCashFlowById(id, ctx))
                .ReturnsAsync(cashFlow);

            _cashFlowRepositoryMock
                .Setup(r => r.DeleteAsync(id, _userId, ctx))
                .ReturnsAsync(1);

            _cashFlowRepositoryMock
                .Setup(r => r.GetCashFlowsAfterAsync(_userId, date, ctx))
                .ReturnsAsync(Enumerable.Empty<CashFlow>());

            // Act
            await _useCase.DeleteCacheFlow(id, ctx);

            // Assert
            _cashFlowRepositoryMock.Verify(
                r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _cacheServiceMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Exactly(2));
        }
    }
}