using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Dtos.User
{
    public sealed record UpdateUserProfileRequestDto
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(120, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 120 caracteres.")]
        public string Name { get; init; } = string.Empty;

        [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres.")]
        public string? Phone { get; init; }

        public DateTime? BirthDate { get; init; }

        [StringLength(20, ErrorMessage = "O gênero deve ter no máximo 20 caracteres.")]
        public string? Gender { get; init; }
    }
}