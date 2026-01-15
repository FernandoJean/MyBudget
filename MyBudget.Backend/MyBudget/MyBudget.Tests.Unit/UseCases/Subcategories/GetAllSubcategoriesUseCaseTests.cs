using Moq;
using MyBudget.Application.UseCases.Subcategories;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Interfaces.Repositories;

namespace MyBudget.Tests.Unit.UseCases.Subcategories
{
    public sealed class GetAllSubcategoriesUseCaseTests
    {
        [Fact]
        public async Task GetAllSubcategories_ShouldReturnMappedDtos()
        {
            // Arrange
            var repoMock = new Mock<ISubcategoryRepository>();

            var items = new List<SubCategory>
            {
                new(Guid.NewGuid(), "Combustível", Guid.NewGuid(), "Transporte"),
                new(Guid.NewGuid(), "Supermercado", Guid.NewGuid(), "Alimentação")
            };

            repoMock
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(items);

            var useCase = new GetAllSubcategoriesUseCase(repoMock.Object);

            // Act
            var result = await useCase.GetAllSubcategories(CancellationToken.None);
            var list = result.ToList();

            // Assert
            Assert.NotNull(list);
            Assert.Equal(items.Count, list.Count);

            for (int i = 0; i < items.Count; i++)
            {
                Assert.Equal(items[i].Id, list[i].Id);
                Assert.Equal(items[i].Name, list[i].Name);
                Assert.Equal(items[i].CategoryId, list[i].CategoryId);
                Assert.Equal(items[i].CategoryName ?? string.Empty, list[i].CategoryName);
            }

            repoMock.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllSubcategories_WhenNoItems_ReturnsEmptyList()
        {
            // Arrange
            var repoMock = new Mock<ISubcategoryRepository>();

            repoMock
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<SubCategory>());

            var useCase = new GetAllSubcategoriesUseCase(repoMock.Object);

            // Act
            var result = await useCase.GetAllSubcategories(CancellationToken.None);
            var list = result.ToList();

            // Assert
            Assert.NotNull(list);
            Assert.Empty(list);

            repoMock.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}