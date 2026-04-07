using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.CashFlows;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Enums;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.CashFlows
{
    public sealed class CreateCashFlowUseCaseTests
    {
        private readonly Mock<ICashFlowRepository> _cashFlowRepositoryMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly CreateCashFlowUseCase _useCase;
        private readonly Guid _userId = Guid.NewGuid();

        public CreateCashFlowUseCaseTests()
        {
            _cashFlowRepositoryMock = new Mock<ICashFlowRepository>();
            _cacheServiceMock = new Mock<ICacheService>();

            _useCase = new CreateCashFlowUseCase(
                _cashFlowRepositoryMock.Object,
                _cacheServiceMock.Object);
        }

        [Fact]
        public async Task CreateCashFlow_WhenThereAreAffectedCashFlows_UpdatesBalances_AddsCashFlow_AndRemovesCache()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var date = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc);

            var existingCashFlows = new List<CashFlow>
            {
                new(_userId, Guid.NewGuid(), FlowType.Income, date.AddDays(1), 100, 1000),
                new(_userId, Guid.NewGuid(), FlowType.Expense, date.AddDays(2), 200, 800)
            };

            var newCashFlow = new CashFlow(
                _userId,
                Guid.NewGuid(),
                FlowType.Expense,
                date,
                300,
                700);

            _cashFlowRepositoryMock
                .Setup(r => r.GetCashFlowsAfterAsync(_userId, date, ctx))
                .ReturnsAsync(existingCashFlows);

            _cashFlowRepositoryMock
                .Setup(r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), ctx))
                .ReturnsAsync(1);

            _cashFlowRepositoryMock
                .Setup(r => r.AddAsync(newCashFlow, ctx))
                .Returns(Task.CompletedTask);

            // Act
            await _useCase.CreateCashFlow(newCashFlow, ctx);

            // Assert
            _cashFlowRepositoryMock.Verify(
                r => r.GetCashFlowsAfterAsync(_userId, date, ctx),
                Times.Once);

            _cashFlowRepositoryMock.Verify(
                r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), ctx),
                Times.Exactly(existingCashFlows.Count));

            _cashFlowRepositoryMock.Verify(
                r => r.AddAsync(newCashFlow, ctx),
                Times.Once);

            _cacheServiceMock.Verify(
                c => c.Remove(string.Format(CacheKeys.CashFlowAll, _userId)),
                Times.Once);
        }

        [Fact]
        public async Task CreateCashFlow_WhenNoAffectedCashFlows_AddsCashFlow_AndRemovesCache()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var date = new DateTime(2025, 1, 5, 0, 0, 0, DateTimeKind.Utc);

            var cashFlow = new CashFlow(
                _userId,
                Guid.NewGuid(),
                FlowType.Income,
                date,
                2000,
                2000);

            _cashFlowRepositoryMock
                .Setup(r => r.GetCashFlowsAfterAsync(_userId, date, ctx))
                .ReturnsAsync(Enumerable.Empty<CashFlow>());

            _cashFlowRepositoryMock
                .Setup(r => r.AddAsync(cashFlow, ctx))
                .Returns(Task.CompletedTask);

            // Act
            await _useCase.CreateCashFlow(cashFlow, ctx);

            // Assert
            _cashFlowRepositoryMock.Verify(
                r => r.UpdateCashFlowAsync(It.IsAny<CashFlow>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _cashFlowRepositoryMock.Verify(
                r => r.AddAsync(cashFlow, ctx),
                Times.Once);

            _cacheServiceMock.Verify(
                c => c.Remove(string.Format(CacheKeys.CashFlowAll, _userId)),
                Times.Once);
        }
    }
}