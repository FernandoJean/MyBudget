using System.ComponentModel.DataAnnotations;

namespace MyBudget.Infrastructure.Persistence.Exceptions
{
    /// <summary>
    /// Não é possível excluir pois existem registros relacionados.
    /// </summary>
    public sealed class CannotDeleteEntityWithRelationsException : ValidationException
    {
        /// <summary>
        /// Não é possível excluir pois existem registros relacionados.
        /// </summary>
        public CannotDeleteEntityWithRelationsException() : base(string.Format(Resources.Exceptions.RepositoriesException.CannotDeleteEntityWithRelationsException))
        {
        }
    }
}
