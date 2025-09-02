namespace MyBudget.Domain.Exceptions.Repositories
{
    using System.ComponentModel.DataAnnotations;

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
