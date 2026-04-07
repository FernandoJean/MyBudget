using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.User
{
    public sealed class CreateUserRequestDto
    {
        [Required]
        [StringLength(120, MinimumLength = 3)]
        public string Name { get; init; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; init; } = string.Empty;

        [Required]
        [StringLength(255, MinimumLength = 8)]
        public string Password { get; init; } = string.Empty;

        [Required]
        [Compare(nameof(Password), ErrorMessage = "As senhas não são iguais")]
        public string ConfirmPassword { get; init; } = string.Empty;
    }
}