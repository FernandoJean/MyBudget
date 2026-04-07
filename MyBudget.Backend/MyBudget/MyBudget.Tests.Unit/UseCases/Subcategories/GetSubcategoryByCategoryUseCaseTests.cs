using Moq;
using MyBudget.Application.Services.Interfaces;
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
            var userId = Guid.NewGuid();

            var category = new Category(categoryId, userId, "Transporte", 0);

            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var getCategoryMock = new Mock<IGetCategoryByIdUseCase>();
            var userMock = new Mock<ICurrentUserService>();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

            getCategoryMock
                .Setup(g => g.GetCategoryById(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);

            var cacheKey = string.Format(CacheKeys.SubCategoryByCategory, category.Id, userId);

            var cached = new CategoryWithSubcategoriesDto
            {
                Id = categoryId,
                Name = "Transporte",
                Subcategories = new[] { new SubcategoryListItemDto { Id = Guid.NewGuid(), Name = "Combustível" } }
            };

            cacheMock
                .Setup(c => c.Get<CategoryWithSubcategoriesDto>(cacheKey))
                .Returns(cached);

            var useCase = new GetSubcategoryByCategoryUseCase(
                repoMock.Object,
                cacheMock.Object,
                getCategoryMock.Object,
                userMock.Object
            );

            // Act
            var result = await useCase.GetSubcategoriesByCategoryId(categoryId, CancellationToken.None);

            // Assert
            Assert.Same(cached, result);

            repoMock.Verify(
                r => r.GetSubcategoryByCategoryIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                Times.Never);

            cacheMock.Verify(
                c => c.Get<CategoryWithSubcategoriesDto>(cacheKey),
                Times.Once);
        }

        [Fact]
        public async Task GetSubcategoriesByCategoryId_WhenNotCached_ReturnsFromRepositoryAndSetsCache()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var category = new Category(categoryId, userId, "Alimentacao", 0);

            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var getCategoryMock = new Mock<IGetCategoryByIdUseCase>();
            var userMock = new Mock<ICurrentUserService>();

            userMock
                .Setup(u => u.GetUserId())
                .Returns(userId);

            getCategoryMock
                .Setup(g => g.GetCategoryById(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);

            var cacheKey = string.Format(CacheKeys.SubCategoryByCategory, category.Id, userId);

            cacheMock
                .Setup(c => c.Get<CategoryWithSubcategoriesDto>(cacheKey))
                .Returns((CategoryWithSubcategoriesDto?)null);

            var repoResult = new List<SubcategoryResponseDto>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Padaria",
                    CategoryId = categoryId,
                    CategoryName = "Alimentacao"
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Carnes",
                    CategoryId = categoryId,
                    CategoryName = "Alimentacao"
                }
            };

            repoMock
                .Setup(r => r.GetSubcategoryByCategoryIdAsync(categoryId, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(repoResult);

            var useCase = new GetSubcategoryByCategoryUseCase(
                repoMock.Object,
                cacheMock.Object,
                getCategoryMock.Object,
                userMock.Object
            );

            // Act
            var result = await useCase.GetSubcategoriesByCategoryId(categoryId, CancellationToken.None);

            // Assert
            var items = result.Subcategories.ToList();

            Assert.Equal(repoResult.Count, items.Count);

            for (int i = 0; i < repoResult.Count; i++)
            {
                Assert.Equal(repoResult[i].Id, items[i].Id);
                Assert.Equal(repoResult[i].Name, items[i].Name);
            }

            repoMock.Verify(
                r => r.GetSubcategoryByCategoryIdAsync(categoryId, userId, It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(
                c => c.Set(cacheKey, It.IsAny<CategoryWithSubcategoriesDto>(), It.IsAny<TimeSpan?>()),
                Times.Once);
        }
    }
}