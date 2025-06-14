namespace MyBudget.Core.Dtos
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
