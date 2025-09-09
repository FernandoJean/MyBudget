using MyBudget.Domain.Dtos.Category;

namespace MyBudget.Application.UseCases.Categories.Interfaces
{
    public interface IUpdateCategoryUseCase
    {
        Task UpdateCategory(Guid id, UpdateCategoryRequestDto updateCategoryDto, CancellationToken ctx);
    }
}
