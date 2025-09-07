using System.ComponentModel.DataAnnotations;

namespace MyBudget.Infrastructure.Persistence.Exceptions
{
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
