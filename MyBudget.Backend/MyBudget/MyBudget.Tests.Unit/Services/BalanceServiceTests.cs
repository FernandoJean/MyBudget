using Moq;
using MyBudget.Application.Services;
using MyBudget.Application.UseCases.CashFlows.Interfaces;
using MyBudget.Application.UseCases.Expenses.Exceptions;

namespace MyBudget.Tests.Unit.Services
{
    public sealed class BalanceServiceTests
    {
        private readonly Mock<IGetBalanceUseCase> _getBalanceUseCaseMock;
        private readonly BalanceService _service;

        public BalanceServiceTests()
        {
            _getBalanceUseCaseMock = new Mock<IGetBalanceUseCase>();

            _service = new BalanceService(_getBalanceUseCaseMock.Object);
        }

        [Fact]
        public async Task ValidateSufficientBalance_WhenBalanceIsEnough_DoesNotThrow()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var balance = 1000m;
            var amount = 500m;

            _getBalanceUseCaseMock
                .Setup(g => g.GetBalance(ctx))
                .ReturnsAsync(balance);

            // Act
            async Task act() => await _service.ValidateSufficientBalance(amount, ctx);

            // Assert
            await act();

            _getBalanceUseCaseMock.Verify(
                g => g.GetBalance(ctx),
                Times.Once);
        }

        [Fact]
        public async Task ValidateSufficientBalance_WhenBalanceIsInsufficient_ThrowsException()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var balance = 300m;
            var amount = 500m;

            _getBalanceUseCaseMock
                .Setup(g => g.GetBalance(ctx))
                .ReturnsAsync(balance);

            // Act & Assert
            await Assert.ThrowsAsync<InsufficientBalanceException>(() =>
                _service.ValidateSufficientBalance(amount, ctx));

            _getBalanceUseCaseMock.Verify(
                g => g.GetBalance(ctx),
                Times.Once);
        }

        [Fact]
        public async Task CalculateBalanceAfterDebit_ReturnsCorrectBalance()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var balance = 1000m;
            var amount = 250m;

            _getBalanceUseCaseMock
                .Setup(g => g.GetBalance(ctx))
                .ReturnsAsync(balance);

            // Act
            var result = await _service.CalculateBalanceAfterDebit(amount, ctx);

            // Assert
            Assert.Equal(750m, result);

            _getBalanceUseCaseMock.Verify(
                g => g.GetBalance(ctx),
                Times.Once);
        }

        [Fact]
        public async Task CalculateBalanceAfterCredit_ReturnsCorrectBalance()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var balance = 1000m;
            var amount = 400m;

            _getBalanceUseCaseMock
                .Setup(g => g.GetBalance(ctx))
                .ReturnsAsync(balance);

            // Act
            var result = await _service.CalculateBalanceAfterCredit(amount, ctx);

            // Assert
            Assert.Equal(1400m, result);

            _getBalanceUseCaseMock.Verify(
                g => g.GetBalance(ctx),
                Times.Once);
        }
    }
}
