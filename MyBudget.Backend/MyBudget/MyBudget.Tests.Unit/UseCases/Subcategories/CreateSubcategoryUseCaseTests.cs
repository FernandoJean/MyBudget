using Moq;
using MyBudget.Application.Services.Interfaces;
using MyBudget.Application.UseCases.Subcategories;
using MyBudget.Application.UseCases.Subcategories.Exceptions;
using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Exceptions.Repositories;
using MyBudget.Domain.Helpers;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Tests.Unit.UseCases.Subcategories
{
    public sealed class CreateSubcategoryUseCaseTests
    {
        [Fact]
        public async Task CreateSubcategory_ShouldAddAndInvalidateCache()
        {
            // Arrange
            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<SubCategory>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var dto = new CreateSubCategoryRequestDto
            {
                Name = "Transporte",
                CategoryId = Guid.NewGuid()
            };

            var getCategoryByIdMock = new Mock<Application.UseCases.Categories.Interfaces.IGetCategoryByIdUseCase>();
            getCategoryByIdMock
                .Setup(x => x.GetCategoryById(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Category { Id = dto.CategoryId, Name = "Categoria" });

            var useCase = new CreateSubcategoryUseCase(
                repoMock.Object,
                cacheMock.Object,
                currentUserServiceMock.Object,
                getCategoryByIdMock.Object);

            // Act
            var result = await useCase.CreateSubcategory(dto, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.Name, result.Name);
            Assert.Equal(dto.CategoryId, result.CategoryId);
            Assert.NotEqual(Guid.Empty, result.Id);

            repoMock.Verify(
                r => r.AddAsync(
                    It.Is<SubCategory>(s =>
                        s.Name == dto.Name &&
                        s.CategoryId == dto.CategoryId &&
                        s.UserId == userId),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            var cacheKey = string.Format(CacheKeys.SubcategoryAll, userId);

            cacheMock.Verify(
                c => c.Remove(cacheKey),
                Times.Once);

            var byCategoryKey = string.Format(MyBudget.Domain.Helpers.CacheKeys.SubCategoryByCategory, dto.CategoryId, userId);
            cacheMock.Verify(c => c.Remove(byCategoryKey), Times.Once);
            Assert.Equal("Categoria", result.CategoryName);
        }

        [Fact]
        public async Task CreateSubcategory_WhenDuplicate_ThrowsSubcategoryAlreadyExistsException()
        {
            // Arrange
            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();
            var currentUserServiceMock = new Mock<ICurrentUserService>();

            var userId = Guid.NewGuid();

            currentUserServiceMock
                .Setup(x => x.GetUserId())
                .Returns(userId);

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<SubCategory>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DuplicateEntryException());

            var getCategoryByIdMock = new Mock<Application.UseCases.Categories.Interfaces.IGetCategoryByIdUseCase>();
            var useCase = new CreateSubcategoryUseCase(
                repoMock.Object,
                cacheMock.Object,
                currentUserServiceMock.Object,
                getCategoryByIdMock.Object);

            var dto = new CreateSubCategoryRequestDto
            {
                Name = "Alimentacao",
                CategoryId = Guid.NewGuid()
            };

            // Act & Assert
            await Assert.ThrowsAsync<SubcategoryAlreadyExistsException>(() =>
                useCase.CreateSubcategory(dto, CancellationToken.None));

            repoMock.Verify(
                r => r.AddAsync(It.IsAny<SubCategory>(), It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(
                c => c.Remove(It.IsAny<string>()),
                Times.Never);
        }
    }
}