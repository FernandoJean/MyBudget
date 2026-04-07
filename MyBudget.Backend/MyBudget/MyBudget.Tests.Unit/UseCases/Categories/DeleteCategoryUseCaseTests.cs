using Moq;
using MyBudget.Application.Services.Interfaces;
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
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var categoryId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            repoMock
                .Setup(r => r.DeleteAsync(categoryId, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            currentUserServiceMock
                .Setup(s => s.GetUserId())
                .Returns(userId);

            var useCase = new DeleteCategoryUseCase(repoMock.Object, cacheMock.Object, currentUserServiceMock.Object);

            // Act
            await useCase.DeleteCategory(categoryId, CancellationToken.None);

            // Assert
            repoMock.Verify(
                r => r.DeleteAsync(categoryId, userId, It.IsAny<CancellationToken>()),
                Times.Once);

            var allKey = string.Format(CacheKeys.CategoryAll, userId);
            var itemKey = string.Format(CacheKeys.CategoryById, categoryId, userId);

            cacheMock.Verify(c => c.Remove(itemKey), Times.Once);
            cacheMock.Verify(c => c.Remove(allKey), Times.Once);
        }

        [Fact]
        public async Task DeleteCategory_WhenCategoryDoesNotExist_ThrowsCategoryIdNotFoundException()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var categoryId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            repoMock
                .Setup(r => r.DeleteAsync(categoryId, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            currentUserServiceMock
                .Setup(s => s.GetUserId())
                .Returns(userId);

            var useCase = new DeleteCategoryUseCase(repoMock.Object, cacheMock.Object, currentUserServiceMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<CategoryIdNotFoundException>(() =>
                useCase.DeleteCategory(categoryId, CancellationToken.None));

            repoMock.Verify(
                r => r.DeleteAsync(categoryId, userId, It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task DeleteCategory_WhenRepositoryThrows_ExceptionIsPropagated()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var categoryId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            repoMock
                .Setup(r => r.DeleteAsync(categoryId, userId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db error"));

            currentUserServiceMock
                .Setup(s => s.GetUserId())
                .Returns(userId);

            var useCase = new DeleteCategoryUseCase(repoMock.Object, cacheMock.Object, currentUserServiceMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                useCase.DeleteCategory(categoryId, CancellationToken.None));

            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}