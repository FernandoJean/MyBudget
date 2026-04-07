using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Subcategories;
using MyBudget.Application.UseCases.Subcategories.Exceptions;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Subcategories
{
    public sealed class DeleteSubcategoryUseCaseTests
    {
        [Fact]
        public async Task DeleteSubcategory_ShouldDeleteAndInvalidateCache()
        {
            // Arrange
            var id = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.DeleteAsync(id, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var useCase = new DeleteSubcategoryUseCase(
                repoMock.Object,
                cacheMock.Object,
                currentUserServiceMock.Object);

            // Act
            await useCase.DeleteSubcategory(id, CancellationToken.None);

            // Assert
            repoMock.Verify(
                r => r.DeleteAsync(id, userId, It.IsAny<CancellationToken>()),
                Times.Once);

            var allKey = string.Format(CacheKeys.SubcategoryAll, userId);
            var itemKey = string.Format(CacheKeys.SubcategoryById, id, userId);

            cacheMock.Verify(c => c.Remove(itemKey), Times.Once);
            cacheMock.Verify(c => c.Remove(allKey), Times.Once);
        }

        [Fact]
        public async Task DeleteSubcategory_WhenNotFound_ThrowsSubcategoryIdNotFoundException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.DeleteAsync(id, userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            var useCase = new DeleteSubcategoryUseCase(
                repoMock.Object,
                cacheMock.Object,
                currentUserServiceMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<SubcategoryIdNotFoundException>(() =>
                useCase.DeleteSubcategory(id, CancellationToken.None));

            repoMock.Verify(
                r => r.DeleteAsync(id, userId, It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(
                c => c.Remove(It.IsAny<string>()),
                Times.Never);
        }
    }
}