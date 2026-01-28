using Moq;
using MyBudget.Application.UseCases.Categories;
using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Categories
{
    public sealed class GetCategoryByIdUseCaseTests
    {
        private readonly Mock<ICategoryRepository> _repoMock;
        private readonly Mock<ICacheService> _cacheMock;
        private readonly GetCategoryByIdUseCase _useCase;

        public GetCategoryByIdUseCaseTests()
        {
            _repoMock = new Mock<ICategoryRepository>();
            _cacheMock = new Mock<ICacheService>();

            _useCase = new GetCategoryByIdUseCase(
                _repoMock.Object,
                _cacheMock.Object);
        }

        [Fact]
        public async Task GetCategoryById_WhenCategoryExistsInCache_ReturnsCachedCategory()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.CategoryKey, id);

            var cachedCategory = new Category("Alimentação");

            _cacheMock
                .Setup(c => c.Get<Category>(cacheKey))
                .Returns(cachedCategory);

            // Act
            var result = await _useCase.GetCategoryById(id, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(cachedCategory, result);

            _repoMock.Verify(
                r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                Times.Never);

            _cacheMock.Verify(
                c => c.Set(It.IsAny<string>(), It.IsAny<Category>(), It.IsAny<TimeSpan?>()),
                Times.Never);
        }

        [Fact]
        public async Task GetCategoryById_WhenNotInCache_FetchesFromRepository_StoresInCache_AndReturnsCategory()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.CategoryKey, id);

            var category = new Category("Transporte");

            _cacheMock
                .Setup(c => c.Get<Category>(cacheKey))
                .Returns((Category?)null);

            _repoMock
                .Setup(r => r.GetByIdAsync(id, ctx))
                .ReturnsAsync(category);

            // Act
            var result = await _useCase.GetCategoryById(id, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(category, result);

            _repoMock.Verify(
                r => r.GetByIdAsync(id, ctx),
                Times.Once);

            _cacheMock.Verify(
                c => c.Set(cacheKey, category, It.IsAny<TimeSpan?>()),
                Times.Once);
        }

        [Fact]
        public async Task GetCategoryById_WhenCategoryDoesNotExist_ThrowsCategoryIdNotFoundException()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.CategoryKey, id);

            _cacheMock
                .Setup(c => c.Get<Category>(cacheKey))
                .Returns((Category?)null);

            _repoMock
                .Setup(r => r.GetByIdAsync(id, ctx))
                .ReturnsAsync((Category?)null);

            // Act & Assert
            await Assert.ThrowsAsync<CategoryIdNotFoundException>(() =>
                _useCase.GetCategoryById(id, ctx));

            _repoMock.Verify(
                r => r.GetByIdAsync(id, ctx),
                Times.Once);

            _cacheMock.Verify(
                c => c.Set(It.IsAny<string>(), It.IsAny<Category>(), It.IsAny<TimeSpan?>()),
                Times.Never);
        }
    }
}
