using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Subcategories;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Subcategories
{
    public sealed class GetAllSubcategoriesUseCaseTests
    {
        [Fact]
        public async Task GetAllSubcategories_ShouldReturnMappedDtos()
        {
            // Arrange
            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var userMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            userMock.Setup(x => x.GetUserId()).Returns(userId);

            cacheMock
                .Setup(x => x.Get<IEnumerable<object>>(It.IsAny<string>()))
                .Returns((IEnumerable<object>)null!);

            var items = new List<SubCategory>
            {
                new(Guid.NewGuid(), userId, "Combustível", Guid.NewGuid(), "Transporte"),
                new(Guid.NewGuid(), userId, "Supermercado", Guid.NewGuid(), "Alimentação")
            };

            repoMock
                .Setup(r => r.GetAllAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(items);

            var useCase = new GetAllSubcategoriesUseCase(
                repoMock.Object,
                cacheMock.Object,
                userMock.Object
            );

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

            repoMock.Verify(r => r.GetAllAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllSubcategories_WhenCacheExists_ShouldReturnCache()
        {
            // Arrange
            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var userMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            userMock.Setup(x => x.GetUserId()).Returns(userId);

            var cached = new List<SubcategoryResponseDto>();

            cacheMock
                .Setup(x => x.Get<IEnumerable<SubcategoryResponseDto>>(It.IsAny<string>()))
                .Returns(cached);

            var useCase = new GetAllSubcategoriesUseCase(
                repoMock.Object,
                cacheMock.Object,
                userMock.Object
            );

            // Act
            var result = await useCase.GetAllSubcategories(CancellationToken.None);

            // Assert
            Assert.NotNull(result);

            repoMock.Verify(r => r.GetAllAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}