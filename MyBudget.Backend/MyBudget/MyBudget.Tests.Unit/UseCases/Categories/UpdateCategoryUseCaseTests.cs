using Moq;
using MyBudget.Application.UseCases.Categories;
using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Categories
{
    public sealed class UpdateCategoryUseCaseTests
    {
        private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
        private readonly Mock<ICacheService> _cacheServiceMock;
        private readonly UpdateCategoryUseCase _useCase;

        public UpdateCategoryUseCaseTests()
        {
            _categoryRepositoryMock = new Mock<ICategoryRepository>();
            _cacheServiceMock = new Mock<ICacheService>();

            _useCase = new UpdateCategoryUseCase(
                _categoryRepositoryMock.Object,
                _cacheServiceMock.Object);
        }

        [Fact]
        public async Task UpdateCategory_WhenCategoryExists_UpdatesAndInvalidatesCache()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var categoryId = Guid.NewGuid();

            var dto = new UpdateCategoryRequestDto
            {
                Name = "Nova Categoria"
            };

            _categoryRepositoryMock
                .Setup(r => r.UpdateAsync(categoryId, dto, ctx))
                .ReturnsAsync(1);

            // Act
            await _useCase.UpdateCategory(categoryId, dto, ctx);

            // Assert
            _categoryRepositoryMock.Verify(
                r => r.UpdateAsync(categoryId, dto, ctx),
                Times.Once);

            var itemKey = string.Format(CacheKeys.CategoryKey, categoryId);
            _cacheServiceMock.Verify(c => c.Remove(itemKey), Times.Once);
            _cacheServiceMock.Verify(c => c.Remove(CacheKeys.Category), Times.Once);
        }

        [Fact]
        public async Task UpdateCategory_WhenCategoryDoesNotExist_ThrowsCategoryIdNotFoundException()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var categoryId = Guid.NewGuid();

            var dto = new UpdateCategoryRequestDto
            {
                Name = "Categoria Inexistente"
            };

            _categoryRepositoryMock
                .Setup(r => r.UpdateAsync(categoryId, dto, ctx))
                .ReturnsAsync(0);

            // Act & Assert
            await Assert.ThrowsAsync<CategoryIdNotFoundException>(() =>
                _useCase.UpdateCategory(categoryId, dto, ctx));

            _categoryRepositoryMock.Verify(
                r => r.UpdateAsync(categoryId, dto, ctx),
                Times.Once);

            _cacheServiceMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task UpdateCategory_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            var ctx = CancellationToken.None;
            var categoryId = Guid.NewGuid();

            var dto = new UpdateCategoryRequestDto
            {
                Name = "Erro"
            };

            _categoryRepositoryMock
                .Setup(r => r.UpdateAsync(categoryId, dto, ctx))
                .ThrowsAsync(new InvalidOperationException("db error"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _useCase.UpdateCategory(categoryId, dto, ctx));

            _cacheServiceMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}
