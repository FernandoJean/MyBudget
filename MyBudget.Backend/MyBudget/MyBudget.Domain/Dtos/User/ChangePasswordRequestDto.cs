using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.User
{
    public sealed record ChangePasswordRequestDto
    {
        [Required(ErrorMessage = "A senha atual é obrigatória.")]
        public string CurrentPassword { get; init; } = string.Empty;

        [Required(ErrorMessage = "A nova senha é obrigatória.")]
        [MinLength(8, ErrorMessage = "A nova senha deve ter no mínimo 8 caracteres.")]
        public string NewPassword { get; init; } = string.Empty;

        [Required(ErrorMessage = "A confirmação da nova senha é obrigatória.")]
        [Compare(nameof(NewPassword), ErrorMessage = "A nova senha e a confirmação não conferem.")]
        public string ConfirmNewPassword { get; init; } = string.Empty;
    }
}