namespace MyBudget.Domain.Dtos.User
{
    public sealed record UserProfileResponseDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = default!;
        public string Email { get; init; } = default!;
        public string? Phone { get; init; }
        public DateTime? BirthDate { get; init; }
        public string? Gender { get; init; }
        public string? AvatarUrl { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}