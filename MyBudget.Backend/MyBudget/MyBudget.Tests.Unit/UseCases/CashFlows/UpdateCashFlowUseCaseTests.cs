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
    public sealed class UpdateCashFlowUseCaseTests
    {
        private readonly Mock<ICashFlowRepository> _cashFlowRepositoryMock;
        private readonly Mock<IGetCashFlowByIdUseCase> _getCashFlowByIdUseCaseMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;
        private readonly Guid _userId = Guid.NewGuid();

        private readonly UpdateCashFlowUseCase _useCase;

        public UpdateCashFlowUseCaseTests()
        {
            _cashFlowRepositoryMock = new Mock<ICashFlowRepository>();
            _getCashFlowByIdUseCaseMock = new Mock<IGetCashFlowByIdUseCase>();
            _cacheServiceMock = new Mock<ICacheService>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _currentUserServiceMock
                .Setup(s => s.GetUserId())
                .Returns(_userId);

            _useCase = new UpdateCashFlowUseCase(
                _cashFlowRepositoryMock.Object,
                _getCashFlowByIdUseCaseMock.Object,
                _cacheServiceMock.Object,
                _currentUserServiceMock.Object);
        }

        [Fact]
        public async Task UpdateCashFlow_WhenHasAffectedCashFlows_UpdatesAllAndInvalidatesCache()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();

            var originalDate = new DateTime(2025, 01, 10, 0, 0, 0, DateTimeKind.Utc);
            var newDate = new DateTime(2025, 01, 15, 0, 0, 0, DateTimeKind.Utc);

            var cashFlow = new CashFlow(
                _userId,
                id,
                FlowType.Income,
                originalDate,
                100,
                1000);

            var affected1 = new CashFlow(_userId, Guid.NewGuid(), FlowType.Income, newDate.AddDays(1), 50, 1050);
            var affected2 = new CashFlow(_userId, Guid.NewGuid(), FlowType.Expense, newDate.AddDays(2), 30, 1020);

            _getCashFlowByIdUseCaseMock
                .Setup(g => g.GetCashFlowById(id, ctx))
                .ReturnsAsync(cashFlow);

            _cashFlowRepositoryMock
                .Setup(r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), ctx))
                .ReturnsAsync(1);

            _cashFlowRepositoryMock
                .Setup(r => r.GetCashFlowsAfterAsync(_userId, newDate, ctx))
                .ReturnsAsync(new[] { affected1, affected2 });

            // Act
            await _useCase.UpdateCashFlow(id, 200, newDate, ctx);

            // Assert
            _cashFlowRepositoryMock.Verify(
                r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), ctx),
                Times.Exactly(3));

            var itemKey = string.Format(CacheKeys.CashFlowById, id, _userId);
            _cacheServiceMock.Verify(c => c.Remove(itemKey), Times.Once);
            _cacheServiceMock.Verify(c => c.Remove(string.Format(CacheKeys.CashFlowAll, _userId)), Times.Once);
        }

        [Fact]
        public async Task UpdateCashFlow_WhenNoRowsAffected_ThrowsException()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();

            var cashFlow = new CashFlow(
                _userId,
                id,
                FlowType.Expense,
                DateTime.UtcNow,
                100,
                500);

            _getCashFlowByIdUseCaseMock
                .Setup(g => g.GetCashFlowById(id, ctx))
                .ReturnsAsync(cashFlow);

            _cashFlowRepositoryMock
                .Setup(r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), ctx))
                .ReturnsAsync(0);

            // Act & Assert
            await Assert.ThrowsAsync<CashFlowIdNotFoundException>(() =>
                _useCase.UpdateCashFlow(id, 200, DateTime.UtcNow, ctx));

            _cacheServiceMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task UpdateCashFlow_WhenNoAffectedCashFlows_UpdatesOnlyMainAndInvalidatesCache()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();

            var date = new DateTime(2025, 01, 10, 0, 0, 0, DateTimeKind.Utc);

            var cashFlow = new CashFlow(
                _userId,
                id,
                FlowType.Income,
                date,
                100,
                1000);

            _getCashFlowByIdUseCaseMock
                .Setup(g => g.GetCashFlowById(id, ctx))
                .ReturnsAsync(cashFlow);

            _cashFlowRepositoryMock
                .Setup(r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), ctx))
                .ReturnsAsync(1);

            _cashFlowRepositoryMock
                .Setup(r => r.GetCashFlowsAfterAsync(_userId, date, ctx))
                .ReturnsAsync(Enumerable.Empty<CashFlow>());

            // Act
            await _useCase.UpdateCashFlow(id, 150, date, ctx);

            // Assert
            _cashFlowRepositoryMock.Verify(
                r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), ctx),
                Times.Once);

            _cacheServiceMock.Verify(
                c => c.Remove(string.Format(CacheKeys.CashFlowAll, _userId)),
                Times.Once);
        }
    }
}