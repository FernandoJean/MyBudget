namespace MyBudget.Domain.Dtos.User
{
    public record UpdateUserProfileRequestDto
    {
        public string Name { get; init; } = default!;
        public string? Phone { get; init; }
        public DateTime? BirthDate { get; init; }
        public string? Gender { get; init; }
    }
}