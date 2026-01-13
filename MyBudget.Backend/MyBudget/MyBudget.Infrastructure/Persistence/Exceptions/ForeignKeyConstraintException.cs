using System.ComponentModel.DataAnnotations;

namespace MyBudget.Infrastructure.Persistence.Exceptions
{
    /// <summary>
    /// A Foreign Key não foi identificada na tabela de origem.
    /// </summary>
    public sealed class ForeignKeyConstraintException : ValidationException
    {
        private static readonly string DefaultMessage = Resources.Exceptions.RepositoriesException.ForeignKeyConstraintException;

        /// <summary>
        /// A Foreign Key não foi identificada na tabela de origem.
        /// </summary>
        public ForeignKeyConstraintException() : base(DefaultMessage)
        {
        }
    }
}