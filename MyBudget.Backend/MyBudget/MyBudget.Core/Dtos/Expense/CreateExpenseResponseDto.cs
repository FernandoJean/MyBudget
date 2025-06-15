namespace MyBudget.Core.Dtos.Expense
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
