namespace MyBudget.Application.Services.Interfaces
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) GenerateAccessToken(Guid userId, string email);
    }
}