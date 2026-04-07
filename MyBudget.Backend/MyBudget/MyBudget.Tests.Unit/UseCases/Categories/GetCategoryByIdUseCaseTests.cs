using Moq;
using MyBudget.Application.Services.Interfaces;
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
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;
        private readonly GetCategoryByIdUseCase _useCase;

        private readonly Guid _userId = Guid.NewGuid();

        public GetCategoryByIdUseCaseTests()
        {
            _repoMock = new Mock<ICategoryRepository>();
            _cacheMock = new Mock<ICacheService>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _currentUserServiceMock
                .Setup(c => c.GetUserId())
                .Returns(_userId);

            _useCase = new GetCategoryByIdUseCase(
                _repoMock.Object,
                _cacheMock.Object,
                _currentUserServiceMock.Object);
        }

        [Fact]
        public async Task GetCategoryById_WhenCategoryExistsInCache_ReturnsCachedCategory()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var id = Guid.NewGuid();
            var cacheKey = string.Format(CacheKeys.CategoryById, id, _userId);

            var cachedCategory = new Category(id, _userId, "Alimentação", 0);

            _cacheMock
                .Setup(c => c.Get<Category>(cacheKey))
                .Returns(cachedCategory);

            // Act
            var result = await _useCase.GetCategoryById(id, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(cachedCategory, result);

            _repoMock.Verify(
                r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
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
            var cacheKey = string.Format(CacheKeys.CategoryById, id, _userId);

            var category = new Category(id, _userId, "Transporte", 0);

            _cacheMock
                .Setup(c => c.Get<Category>(cacheKey))
                .Returns((Category?)null);

            _repoMock
                .Setup(r => r.GetByIdAsync(id, _userId, ctx))
                .ReturnsAsync(category);

            // Act
            var result = await _useCase.GetCategoryById(id, ctx);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(category, result);

            _repoMock.Verify(
                r => r.GetByIdAsync(id, _userId, ctx),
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
            var cacheKey = string.Format(CacheKeys.CategoryById, id, _userId);

            _cacheMock
                .Setup(c => c.Get<Category>(cacheKey))
                .Returns((Category?)null);

            _repoMock
                .Setup(r => r.GetByIdAsync(id, _userId, ctx))
                .ReturnsAsync((Category?)null);

            // Act & Assert
            await Assert.ThrowsAsync<CategoryIdNotFoundException>(() =>
                _useCase.GetCategoryById(id, ctx));

            _repoMock.Verify(
                r => r.GetByIdAsync(id, _userId, ctx),
                Times.Once);

            _cacheMock.Verify(
                c => c.Set(It.IsAny<string>(), It.IsAny<Category>(), It.IsAny<TimeSpan?>()),
                Times.Never);
        }
    }
}