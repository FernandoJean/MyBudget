using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Dtos.RecurringExpense
{
    public sealed record RecurringExpenseResponseDto(
        Guid Id,
        string Title,
        AmountType AmountType,
        decimal BaseAmount,
        int DueDay,
        bool IsActive,
        Guid SubCategoryId,
        string? Observation
    );
}