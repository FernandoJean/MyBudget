namespace MyBudget.Domain.Interfaces.UseCases
{
    using MyBudget.Domain.Dtos.Category;
    using MyBudget.Domain.Entities;

    public interface ICategoryUseCase
    {
        Task<Category> Post(CreateCategoryRequestDto createCategoryDto, CancellationToken ctx);
        Task<IEnumerable<CategoryResponseDto>> GetAll(CancellationToken ctx);
        Task Delete(Guid id, CancellationToken ctx);
        Task Put(Guid id, UpdateCategoryDto updateCategoryDto, CancellationToken ctx);
    }
}
