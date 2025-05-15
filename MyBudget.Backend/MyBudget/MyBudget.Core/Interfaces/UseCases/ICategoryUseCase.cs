namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Entities;

    public interface ICategoryUseCase
    {
        Task<Category> Post(CreateCategoryDto createCategoryDto, CancellationToken ctx);
    }
}
