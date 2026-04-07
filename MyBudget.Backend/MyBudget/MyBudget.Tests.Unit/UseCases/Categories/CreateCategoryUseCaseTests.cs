using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Categories;
using MyBudget.Application.UseCases.Categories.Exceptions;
using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Exceptions.Repositories;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Categories
{
    public sealed class CreateCategoryUseCaseTests
    {
        [Fact]
        public async Task CreateCategory_ShouldAddAndInvalidateCache()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new CreateCategoryUseCase(repoMock.Object, cacheMock.Object, currentUserServiceMock.Object);

            var dto = new CreateCategoryRequestDto
            {
                Name = "Alimentação"
            };

            // Act
            var result = await useCase.CreateCategory(dto, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.Name, result.Name);
            Assert.NotEqual(Guid.Empty, result.Id);

            repoMock.Verify(
                r => r.AddAsync(
                    It.Is<Category>(c => c.Name == dto.Name && c.Id == result.Id),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(c => c.Remove(CacheKeys.CategoryAll), Times.Once);
        }

        [Fact]
        public async Task CreateCategory_WhenDuplicate_ThrowsCategoryAlreadyExistsException()
        {
            // Arrange
            var repoMock = new Mock<ICategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DuplicateEntryException());

            var useCase = new CreateCategoryUseCase(repoMock.Object, cacheMock.Object, currentUserServiceMock.Object);

            var dto = new CreateCategoryRequestDto
            {
                Name = "Transporte"
            };

            // Act & Assert
            await Assert.ThrowsAsync<CategoryAlreadyExistsException>(() =>
                useCase.CreateCategory(dto, CancellationToken.None));

            repoMock.Verify(
                r => r.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(
                c => c.Remove(It.IsAny<string>()),
                Times.Never);
        }
    }
}