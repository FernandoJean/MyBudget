using MyBudget.Domain.Dtos.Category;
using MyBudget.Domain.Entities;

namespace MyBudget.Application.UseCases.Categories.Interfaces
{
    public interface ICreateCategoryUseCase
    {
        Task<CategoryResponseDto> CreateCategory(CreateCategoryRequestDto createCategoryDto, CancellationToken ctx);
    }
}
