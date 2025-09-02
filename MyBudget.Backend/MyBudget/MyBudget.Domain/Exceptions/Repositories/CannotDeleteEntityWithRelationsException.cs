namespace MyBudget.Domain.Exceptions.Repositories
{
    using System.ComponentModel.DataAnnotations;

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
