using Moq;
using MyBudget.Application.UseCases.Expenses;
using MyBudget.Domain.Dtos.Expense;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Tests.Unit.UseCases.Expenses
{
    public sealed class GetUpComingBillsUseCaseTests
    {
        private readonly Mock<IExpenseRepository> _expenseRepositoryMock;
        private readonly GetUpComingBillsUseCase _useCase;

        public GetUpComingBillsUseCaseTests()
        {
            _expenseRepositoryMock = new Mock<IExpenseRepository>();
            _useCase = new GetUpComingBillsUseCase(_expenseRepositoryMock.Object);
        }

        [Fact]
        public async Task GetUpComingBills_WhenRepositoryReturnsBills_ShouldReturnDtos()
        {
            // Arrange
            var bills = new List<GetUpComingBillsDto>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Amount = 100m,
                    Description = "Internet",
                    DueDate = DateTime.UtcNow.AddDays(5)
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Amount = 250m,
                    Description = "Aluguel",
                    DueDate = DateTime.UtcNow.AddDays(10)
                }
            };

            _expenseRepositoryMock
                .Setup(r => r.GetUpComingBillsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(bills);

            // Act
            var result = await _useCase.GetUpComingBills(CancellationToken.None);
            var list = result.ToList();

            // Assert
            Assert.NotNull(list);
            Assert.Equal(bills.Count, list.Count);

            for (int i = 0; i < bills.Count; i++)
            {
                Assert.Equal(bills[i].Id, list[i].Id);
                Assert.Equal(bills[i].Amount, list[i].Amount);
                Assert.Equal(bills[i].Description, list[i].Description);
                Assert.Equal(bills[i].DueDate, list[i].DueDate);
            }

            _expenseRepositoryMock.Verify(
                r => r.GetUpComingBillsAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task GetUpComingBills_WhenRepositoryReturnsEmptyList_ShouldReturnEmptyEnumerable()
        {
            // Arrange
            _expenseRepositoryMock
                .Setup(r => r.GetUpComingBillsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Enumerable.Empty<GetUpComingBillsDto>());

            // Act
            var result = await _useCase.GetUpComingBills(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            _expenseRepositoryMock.Verify(
                r => r.GetUpComingBillsAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task GetUpComingBills_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            _expenseRepositoryMock
                .Setup(r => r.GetUpComingBillsAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _useCase.GetUpComingBills(CancellationToken.None));

            _expenseRepositoryMock.Verify(
                r => r.GetUpComingBillsAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
