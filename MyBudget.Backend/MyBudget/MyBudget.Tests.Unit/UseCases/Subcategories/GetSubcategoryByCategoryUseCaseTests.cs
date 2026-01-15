using Moq;
using MyBudget.Application.UseCases.Categories.Interfaces;
using MyBudget.Application.UseCases.Subcategories;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Subcategories
{
    public sealed class GetSubcategoryByCategoryUseCaseTests
    {
        [Fact]
        public async Task GetSubcategoriesByCategoryId_WhenCached_ReturnsCachedValue()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var category = new Category(categoryId, "Transporte", 0);

            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var getCategoryMock = new Mock<IGetCategoryByIdUseCase>();

            var cacheKey = string.Format(CacheKeys.SubCategoryByCategory, category.Id);

            var cached = new List<SubcategoryResponseDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Combustível", CategoryId = categoryId, CategoryName = "Transporte" }
            };

            getCategoryMock
                .Setup(g => g.GetCategoryById(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);

            cacheMock
                .Setup(c => c.Get<IEnumerable<SubcategoryResponseDto>>(cacheKey))
                .Returns(cached);

            var useCase = new GetSubcategoryByCategoryUseCase(repoMock.Object, cacheMock.Object, getCategoryMock.Object);

            // Act
            var result = await useCase.GetSubcategoriesByCategoryId(categoryId, CancellationToken.None);

            // Assert
            Assert.Same(cached, result);
            repoMock.Verify(r => r.GetSubcategoryByCategoryIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
            cacheMock.Verify(c => c.Get<IEnumerable<SubcategoryResponseDto>>(cacheKey), Times.Once);
        }

        [Fact]
        public async Task GetSubcategoriesByCategoryId_WhenNotCached_ReturnsFromRepositoryAndSetsCache()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var category = new Category(categoryId, "Alimentacao", 0);

            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var getCategoryMock = new Mock<IGetCategoryByIdUseCase>();

            var cacheKey = string.Format(CacheKeys.SubCategoryByCategory, category.Id);

            getCategoryMock
                .Setup(g => g.GetCategoryById(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);

            cacheMock
                .Setup(c => c.Get<IEnumerable<SubcategoryResponseDto>>(It.IsAny<string>()))
                .Returns((IEnumerable<SubcategoryResponseDto>?)null);

            var repoResult = new List<SubcategoryResponseDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Padaria", CategoryId = categoryId, CategoryName = "Padaria" },
                new() { Id = Guid.NewGuid(), Name = "Carnes", CategoryId = categoryId, CategoryName = "Carnes" }
            };

            repoMock
                .Setup(r => r.GetSubcategoryByCategoryIdAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(repoResult);

            var useCase = new GetSubcategoryByCategoryUseCase(repoMock.Object, cacheMock.Object, getCategoryMock.Object);

            // Act
            var result = await useCase.GetSubcategoriesByCategoryId(categoryId, CancellationToken.None);

            // Assert
            var list = Assert.IsType<List<SubcategoryResponseDto>>(result);
            Assert.Equal(repoResult.Count, list.Count);

            for (int i = 0; i < repoResult.Count; i++)
            {
                Assert.Equal(repoResult[i].Id, list[i].Id);
                Assert.Equal(repoResult[i].Name, list[i].Name);
                Assert.Equal(repoResult[i].CategoryId, list[i].CategoryId);
                Assert.Equal(repoResult[i].CategoryName, list[i].CategoryName);
            }

            repoMock.Verify(r => r.GetSubcategoryByCategoryIdAsync(categoryId, It.IsAny<CancellationToken>()), Times.Once);
            cacheMock.Verify(c => c.Set(cacheKey, It.IsAny<IEnumerable<SubcategoryResponseDto>>(), It.IsAny<TimeSpan?>()), Times.Once);
        }
    }
}