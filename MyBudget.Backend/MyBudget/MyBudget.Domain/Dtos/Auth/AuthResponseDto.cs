namespace MyBudget.Domain.Dtos.Auth
{
    public sealed record AuthResponseDto
    {
        public string AccessToken { get; init; } = string.Empty;
        public DateTime ExpiresAt { get; init; }
    }
}