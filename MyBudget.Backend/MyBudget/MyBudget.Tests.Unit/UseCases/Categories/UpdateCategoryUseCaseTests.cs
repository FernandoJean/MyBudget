using Moq;
using MyBudget.Application.Services.Interfaces;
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
        private readonly Mock<ICurrentUserService> _currentUserServiceMock;
        private readonly UpdateCategoryUseCase _useCase;

        private readonly Guid _userId = Guid.NewGuid();

        public UpdateCategoryUseCaseTests()
        {
            _categoryRepositoryMock = new Mock<ICategoryRepository>();
            _cacheServiceMock = new Mock<ICacheService>();
            _currentUserServiceMock = new Mock<ICurrentUserService>();

            _currentUserServiceMock
                .Setup(c => c.GetUserId())
                .Returns(_userId);

            _useCase = new UpdateCategoryUseCase(
                _categoryRepositoryMock.Object,
                _cacheServiceMock.Object,
                _currentUserServiceMock.Object);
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
                .Setup(r => r.UpdateAsync(categoryId, _userId, dto, ctx))
                .ReturnsAsync(1);

            // Act
            await _useCase.UpdateCategory(categoryId, dto, ctx);

            // Assert
            _categoryRepositoryMock.Verify(
                r => r.UpdateAsync(categoryId, _userId, dto, ctx),
                Times.Once);

            var itemKey = string.Format(CacheKeys.CategoryById, categoryId, _userId);
            var allKey = string.Format(CacheKeys.CategoryAll, _userId);

            _cacheServiceMock.Verify(c => c.Remove(itemKey), Times.Once);
            _cacheServiceMock.Verify(c => c.Remove(allKey), Times.Once);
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
                .Setup(r => r.UpdateAsync(categoryId, _userId, dto, ctx))
                .ReturnsAsync(0);

            // Act & Assert
            await Assert.ThrowsAsync<CategoryIdNotFoundException>(() =>
                _useCase.UpdateCategory(categoryId, dto, ctx));

            _categoryRepositoryMock.Verify(
                r => r.UpdateAsync(categoryId, _userId, dto, ctx),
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
                .Setup(r => r.UpdateAsync(categoryId, _userId, dto, ctx))
                .ThrowsAsync(new InvalidOperationException("db error"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _useCase.UpdateCategory(categoryId, dto, ctx));

            _cacheServiceMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}