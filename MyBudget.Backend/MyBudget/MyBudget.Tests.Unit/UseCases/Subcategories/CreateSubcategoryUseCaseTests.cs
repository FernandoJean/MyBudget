using Moq;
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

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<SubCategory>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var useCase = new CreateSubcategoryUseCase(repoMock.Object, cacheMock.Object);

            var dto = new CreateSubCategoryRequestDto
            {
                Name = "Transporte",
                CategoryId = Guid.NewGuid()
            };

            // Act
            var result = await useCase.CreateSubcategory(dto, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(dto.Name, result.Name);
            Assert.Equal(dto.CategoryId, result.CategoryId);
            Assert.NotEqual(Guid.Empty, result.Id);

            repoMock.Verify(
                r => r.AddAsync(
                    It.Is<SubCategory>(s => s.Name == dto.Name && s.CategoryId == dto.CategoryId && s.Id == result.Id),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            cacheMock.Verify(c => c.Remove(CacheKeys.SubcategoryKey), Times.Once);
        }

        [Fact]
        public async Task CreateSubcategory_WhenDuplicate_ThrowsSubcategoryAlreadyExistsException()
        {
            // Arrange
            var repoMock = new Mock<ISubcategoryRepository>();
            var cacheMock = new Mock<ICacheService>();

            repoMock
                .Setup(r => r.AddAsync(It.IsAny<SubCategory>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DuplicateEntryException());

            var useCase = new CreateSubcategoryUseCase(repoMock.Object, cacheMock.Object);

            var dto = new CreateSubCategoryRequestDto
            {
                Name = "Alimentacao",
                CategoryId = Guid.NewGuid()
            };

            // Act & Assert
            await Assert.ThrowsAsync<SubcategoryAlreadyExistsException>(() => useCase.CreateSubcategory(dto, CancellationToken.None));

            repoMock.Verify(r => r.AddAsync(It.IsAny<SubCategory>(), It.IsAny<CancellationToken>()), Times.Once);
            cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
        }
    }
}
