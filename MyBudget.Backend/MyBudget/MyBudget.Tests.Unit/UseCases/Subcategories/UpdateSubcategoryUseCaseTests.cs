using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Subcategories;
using MyBudget.Application.UseCases.Subcategories.Exceptions;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Subcategories
{
    public sealed class UpdateSubcategoryUseCaseTests
    {
        [Fact]
        public async Task UpdateSubcategory_ShouldUpdateAndInvalidateCache()
        {
            // Arrange
            var id = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var userMock = new Mock<ICurrentUserService>();

            userMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.UpdateAsync(id, userId, It.IsAny<UpdateSubcategoryDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var useCase = new UpdateSubcategoryUseCase(
                repoMock.Object,
                cacheMock.Object,
                userMock.Object
            );

            var dto = new UpdateSubcategoryDto
            {
                Name = "Nova Subcategoria",
                CategoryId = Guid.NewGuid()
            };

            // Act
            await useCase.UpdateSubcategory(id, dto, CancellationToken.None);

            // Assert
            repoMock.Verify(
                r => r.UpdateAsync(id, userId, It.IsAny<UpdateSubcategoryDto>(), It.IsAny<CancellationToken>()),
                Times.Once);

            var allKey = string.Format(CacheKeys.SubcategoryAll, userId);
            var itemKey = string.Format(CacheKeys.SubcategoryById, id, userId);

            cacheMock.Verify(c => c.Remove(itemKey), Times.Once);
            cacheMock.Verify(c => c.Remove(allKey), Times.Once);
        }

        [Fact]
        public async Task UpdateSubcategory_WhenNotFound_ThrowsSubcategoryIdNotFoundException()
        {
            // Arrange
            var id = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var userMock = new Mock<ICurrentUserService>();

            userMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.UpdateAsync(id, userId, It.IsAny<UpdateSubcategoryDto>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            var useCase = new UpdateSubcategoryUseCase(
                repoMock.Object,
                cacheMock.Object,
                userMock.Object
            );

            var dto = new UpdateSubcategoryDto
            {
                Name = "Não Existe",
                CategoryId = Guid.NewGuid()
            };

            // Act + Assert
            await Assert.ThrowsAsync<SubcategoryIdNotFoundException>(
                () => useCase.UpdateSubcategory(id, dto, CancellationToken.None));

            repoMock.Verify(
                r => r.UpdateAsync(id, userId, It.IsAny<UpdateSubcategoryDto>(), It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}