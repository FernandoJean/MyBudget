using System.ComponentModel.DataAnnotations;

namespace MyBudget.Infrastructure.Persistence.Exceptions
{
    /// <summary>
    /// A Foreign Key não foi identificada na tabela de origem.
    /// </summary>
    public sealed class ForeignKeyConstraintException : ValidationException
    {
        /// <summary>
        /// A Foreign Key não foi identificada na tabela de origem.
        /// </summary>
        public ForeignKeyConstraintException() : base(string.Format(Resources.Exceptions.RepositoriesException.ForeignKeyConstraintException))
        {
        }
    }
}
