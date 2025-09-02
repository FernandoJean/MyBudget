namespace MyBudget.Domain.Interfaces.UseCases
{
    using MyBudget.Domain.Dtos.Subcategory;
    using MyBudget.Domain.Entities;

    public interface ISubCategoryUseCase
    {
        Task<SubCategory> Post(CreateSubCategoryRequestDto createSubCategoryDto, CancellationToken ctx);
        Task<IEnumerable<SubcategoryResponseDto>> GetAll(CancellationToken ctx);
        Task Put(Guid id, UpdateSubcategoryDto updateSubcategoryDto, CancellationToken ctx);
        Task Delete(Guid id, CancellationToken ctx);
    }
}
