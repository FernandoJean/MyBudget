namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos.Category;
    using MyBudget.Core.Entities;

    public interface ICategoryUseCase
    {
        Task<Category> Post(CreateCategoryRequestDto createCategoryDto, CancellationToken ctx);
        Task<IEnumerable<CategoryResponseDto>> GetAll(CancellationToken ctx);
        Task Delete(Guid id, CancellationToken ctx);
        Task Put(Guid id, UpdateCategoryDto updateCategoryDto, CancellationToken ctx);
    }
}
