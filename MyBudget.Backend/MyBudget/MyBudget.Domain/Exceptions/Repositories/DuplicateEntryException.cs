namespace MyBudget.Domain.Exceptions.Repositories
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Entrada duplicada detectada no banco de dados.
    /// </summary>
    public sealed class DuplicateEntryException : ValidationException
    {
        /// <summary>
        /// Entrada duplicada detectada no banco de dados.
        /// </summary>
        public DuplicateEntryException() : base(string.Format(Resources.Exceptions.RepositoriesException.DuplicateEntryException))
        {
        }
    }
}
