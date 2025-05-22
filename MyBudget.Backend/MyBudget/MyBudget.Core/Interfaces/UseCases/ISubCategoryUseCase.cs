namespace MyBudget.Core.Interfaces.UseCases
{
    using MyBudget.Core.Dtos;
    using MyBudget.Core.Entities;

    public interface ISubCategoryUseCase
    {
        Task<SubCategory> Post(CreateSubCategoryDto createSubCategoryDto, CancellationToken ctx);

        Task<IEnumerable<SubCategory>> GetAll(CancellationToken ctx);
    }
}
