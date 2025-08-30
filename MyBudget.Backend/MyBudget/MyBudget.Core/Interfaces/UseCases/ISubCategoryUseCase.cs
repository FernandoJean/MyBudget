namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos.Subcategory;
    using MyBudget.Core.Entities;

    public interface ISubCategoryUseCase
    {
        Task<SubCategory> Post(CreateSubCategoryRequestDto createSubCategoryDto, CancellationToken ctx);
        Task<IEnumerable<SubcategoryResponseDto>> GetAll(CancellationToken ctx);
        Task Put(Guid id, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx);
        Task Delete(Guid id, CancellationToken ctx);
    }
}
