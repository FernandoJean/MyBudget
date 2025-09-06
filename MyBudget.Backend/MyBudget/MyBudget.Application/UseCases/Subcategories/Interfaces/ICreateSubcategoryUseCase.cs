using MyBudget.Domain.Dtos.Subcategory;
using MyBudget.Domain.Entities;

namespace MyBudget.Application.UseCases.Subcategories.Interfaces
{
    public interface ICreateSubcategoryUseCase
    {
        Task<SubCategory> CreateSubcategory(CreateSubCategoryRequestDto createSubCategoryDto, CancellationToken ctx);
    }
}
