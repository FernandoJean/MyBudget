using Moq;
using MyBudget.Application.UseCases.Categories;
using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Categories
{
    public sealed class DeleteCategoryUseCaseTests
    {
        [Fact]
        public async Task DeleteCategory_WhenCategoryExists_ShouldDeleteAndInvalidateCache()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();

            var categoryId = Guid.NewGuid();

            repoMock
                .Setup(r => r.DeleteAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var useCase = new DeleteCategoryUseCase(repoMock.Object, cacheMock.Object);

            // Act
            await useCase.DeleteCategory(categoryId, CancellationToken.None);

            // Assert
            repoMock.Verify(
                r => r.DeleteAsync(categoryId, It.IsAny<CancellationToken>()),
                Times.Once);

            var itemKey = string.Format(CacheKeys.CategoryKey, categoryId);
            cacheMock.Verify(c => c.Remove(itemKey), Times.Once);
            cacheMock.Verify(c => c.Remove(CacheKeys.Category), Times.Once);
        }

        [Fact]
        public async Task DeleteCategory_WhenCategoryDoesNotExist_ThrowsCategoryIdNotFoundException()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();

            var categoryId = Guid.NewGuid();

            repoMock
                .Setup(r => r.DeleteAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            var useCase = new DeleteCategoryUseCase(repoMock.Object, cacheMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<CategoryIdNotFoundException>(() =>
                useCase.DeleteCategory(categoryId, CancellationToken.None));

            repoMock.Verify(
                r => r.DeleteAsync(categoryId, It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task DeleteCategory_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();

            var categoryId = Guid.NewGuid();

            repoMock
                .Setup(r => r.DeleteAsync(categoryId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            var useCase = new DeleteCategoryUseCase(repoMock.Object, cacheMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                useCase.DeleteCategory(categoryId, CancellationToken.None));

            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}
