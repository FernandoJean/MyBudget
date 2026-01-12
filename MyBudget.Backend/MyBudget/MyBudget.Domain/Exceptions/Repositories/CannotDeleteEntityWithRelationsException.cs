using System.ComponentModel.DataAnnotations;

namespace MyBudget.Domain.Exceptions.Repositories
{
    /// <summary>
    /// Não é possível excluir pois existem registros relacionados.
    /// </summary>
    public sealed class CannotDeleteEntityWithRelationsException : ValidationException
    {
        public static readonly string DefaultMessage = Resources.Exceptions.RepositoriesException.CannotDeleteEntityWithRelationsException;

        /// <summary>
        /// Não é possível excluir pois existem registros relacionados.
        /// </summary>
        public CannotDeleteEntityWithRelationsException() : base(DefaultMessage)
        {
        }
    }
}