namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos.Subcategory;
    using MyBudget.Core.Entities;

    public interface ISubCategoryUseCase
    {
        Task<SubCategory> Post(CreateSubCategoryRequestDto createSubCategoryDto, CancellationToken ctx);

        Task<IEnumerable<SubCategory>> GetAll(CancellationToken ctx);
    }
}
