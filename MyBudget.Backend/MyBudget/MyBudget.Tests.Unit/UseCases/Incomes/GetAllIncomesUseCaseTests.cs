using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Incomes;
using MyBudget.Domain.Dtos;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Tests.Unit.UseCases.Incomes
{
    public sealed class GetAllIncomesUseCaseTests
    {
        [Fact]
        public async Task GetAllIncomes_ShouldReturnMappedDtos()
        {
            // Arrange
            var repoMock = new Mock<IIncomeRepository>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var start = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc);
            var end = new DateTime(2025, 01, 31, 23, 59, 59, DateTimeKind.Utc);

            var filter = new FilterDateDto
            {
                StartDate = start,
                EndDate = end
            };

            var items = new List<Income>
            {
                new(Guid.NewGuid(), start.AddDays(1), "Salary", 1000m),
                new(Guid.NewGuid(), start.AddDays(5), "Bonus", 250m)
            };

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.GetAllAsync(userId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(items);

            var useCase = new GetAllIncomesUseCase(repoMock.Object, currentUserServiceMock.Object);

            // Act
            var result = await useCase.GetAllIncomes(filter, CancellationToken.None);
            var list = result.ToList();

            // Assert
            Assert.NotNull(list);
            Assert.Equal(items.Count, list.Count);

            for (int i = 0; i < items.Count; i++)
            {
                Assert.Equal(items[i].Id, list[i].Id);
                Assert.Equal(items[i].TransactionDate, list[i].TransactionDate);
                Assert.Equal(items[i].Amount, list[i].Amount);
                Assert.Equal(items[i].Description, list[i].Description);
            }

            repoMock.Verify(r => r.GetAllAsync(userId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllIncomes_WhenNoItems_ReturnsEmptyEnumerable()
        {
            // Arrange
            var repoMock = new Mock<IIncomeRepository>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var start = DateTime.UtcNow.Date.AddDays(-7);
            var end = DateTime.UtcNow.Date;

            var filter = new FilterDateDto
            {
                StartDate = start,
                EndDate = end
            };

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock.Setup(r => r.GetAllAsync(userId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>())).ReturnsAsync(Enumerable.Empty<Income>());

            var useCase = new GetAllIncomesUseCase(repoMock.Object, currentUserServiceMock.Object);

            // Act
            var result = await useCase.GetAllIncomes(filter, CancellationToken.None);
            var list = result.ToList();

            // Assert
            Assert.NotNull(list);
            Assert.Empty(list);

            repoMock.Verify(r => r.GetAllAsync(userId, It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}