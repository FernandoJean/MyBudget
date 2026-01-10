using System.ComponentModel.DataAnnotations;

namespace MyBudget.Infrastructure.Persistence.Exceptions
{
    /// <summary>
    /// Entrada duplicada detectada no banco de dados.
    /// </summary>
    public sealed class DuplicateEntryException : ValidationException
    {
        private static readonly string DefaultMessage = Resources.Exceptions.RepositoriesException.DuplicateEntryException;
        
        /// <summary>
        /// Entrada duplicada detectada no banco de dados.
        /// </summary>
        public DuplicateEntryException() : base(DefaultMessage)
        {
        }
    }
}