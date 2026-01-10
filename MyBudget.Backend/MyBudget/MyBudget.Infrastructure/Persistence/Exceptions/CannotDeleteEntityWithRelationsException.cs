using System.ComponentModel.DataAnnotations;

namespace MyBudget.Infrastructure.Persistence.Exceptions
{
    /// <summary>
    /// Não é possível excluir pois existem registros relacionados.
    /// </summary>
    public sealed class CannotDeleteEntityWithRelationsException : ValidationException
    {
        private static readonly string DefaultMessage = Resources.Exceptions.RepositoriesException.CannotDeleteEntityWithRelationsException;

        /// <summary>
        /// Não é possível excluir pois existem registros relacionados.
        /// </summary>
        public CannotDeleteEntityWithRelationsException() : base(DefaultMessage)
        {
        }
    }
}