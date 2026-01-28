using Moq;
using MyBudget.Application.UseCases.Categories;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Categories
{
    public sealed class GetAllCategoriesUseCaseTests
    {
        [Fact]
        public async Task GetAllCategories_WhenCategoriesExistInCache_ReturnsCachedCategories()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();

            var cachedCategories = new List<CategoryResponseDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Food", SubCategoryCount = 3 },
                new() { Id = Guid.NewGuid(), Name = "Transport", SubCategoryCount = 1 }
            };

            cacheMock
                .Setup(c => c.Get<IEnumerable<CategoryResponseDto>>(CacheKeys.Category))
                .Returns(cachedCategories);

            var useCase = new GetAllCategoriesUseCase(repoMock.Object, cacheMock.Object);

            // Act
            var result = await useCase.GetAllCategories(CancellationToken.None);

            // Assert
            Assert.Equal(cachedCategories, result);

            repoMock.Verify(
                r => r.GetAllAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task GetAllCategories_WhenNotInCache_FetchesFromRepository_StoresInCache_AndReturnsCategories()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();

            cacheMock
                .Setup(c => c.Get<IEnumerable<CategoryResponseDto>>(CacheKeys.Category))
                .Returns((IEnumerable<CategoryResponseDto>?)null);

            var categories = new List<Category>
            {
                new("Food") { SubCategoryCount = 2 },
                new("Transport") { SubCategoryCount = 5 }
            };

            repoMock
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(categories);

            var useCase = new GetAllCategoriesUseCase(repoMock.Object, cacheMock.Object);

            // Act
            var result = (await useCase.GetAllCategories(CancellationToken.None)).ToList();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, c => c.Name == "Food" && c.SubCategoryCount == 2);
            Assert.Contains(result, c => c.Name == "Transport" && c.SubCategoryCount == 5);

            repoMock.Verify(
                r => r.GetAllAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task GetAllCategories_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();

            cacheMock
                .Setup(c => c.Get<IEnumerable<CategoryResponseDto>>(CacheKeys.Category))
                .Returns((IEnumerable<CategoryResponseDto>?)null);

            repoMock
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            var useCase = new GetAllCategoriesUseCase(repoMock.Object, cacheMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                useCase.GetAllCategories(CancellationToken.None));

            cacheMock.Verify(
                c => c.Get<IEnumerable<CategoryResponseDto>>(CacheKeys.Category),
                Times.Once);

            cacheMock.Verify(
                c => c.Set(
                    It.IsAny<string>(),
                    It.IsAny<IEnumerable<CategoryResponseDto>>(),
                    It.IsAny<TimeSpan?>()),
                Times.Never);
        }
    }
}
