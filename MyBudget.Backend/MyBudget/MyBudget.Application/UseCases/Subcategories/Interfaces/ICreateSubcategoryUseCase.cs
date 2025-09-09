using MyBudget.Domain.Dtos.Subcategory;

namespace MyBudget.Application.UseCases.Subcategories.Interfaces
{
    public interface ICreateSubcategoryUseCase
    {
        Task<SubcategoryResponseDto> CreateSubcategory(CreateSubCategoryRequestDto createSubCategoryDto, CancellationToken ctx);
    }
}
