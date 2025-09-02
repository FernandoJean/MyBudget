namespace MyBudget.Domain.Dtos.Expense
{
    public sealed class CreateExpenseResponseDto
    {
        public Guid Id { get; set; }

        public CreateExpenseResponseDto(Guid id)
        {
            Id = id;
        }
    }
}
