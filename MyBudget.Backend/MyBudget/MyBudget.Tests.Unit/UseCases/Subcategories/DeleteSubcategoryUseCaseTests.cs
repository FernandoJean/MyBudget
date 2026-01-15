using Moq;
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
            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();

            repoMock
                .Setup(r => r.DeleteAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var useCase = new DeleteSubcategoryUseCase(repoMock.Object, cacheMock.Object);

            // Act
            await useCase.DeleteSubcategory(id, CancellationToken.None);

            repoMock.Verify(r => r.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);

            var itemKey = string.Format(CacheKeys.SubcategoryKey, id);
            cacheMock.Verify(c => c.Remove(itemKey), Times.Once);
            cacheMock.Verify(c => c.Remove(CacheKeys.Subcategory), Times.Once);
        }

        [Fact]
        public async Task DeleteSubcategory_WhenNotFound_ThrowsSubcategoryIdNotFoundException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();

            repoMock
                .Setup(r => r.DeleteAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            var useCase = new DeleteSubcategoryUseCase(repoMock.Object, cacheMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<SubcategoryIdNotFoundException>(() => useCase.DeleteSubcategory(id, CancellationToken.None));

            repoMock.Verify(r => r.DeleteAsync(id, It.IsAny<CancellationToken>()), Times.Once);
            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}