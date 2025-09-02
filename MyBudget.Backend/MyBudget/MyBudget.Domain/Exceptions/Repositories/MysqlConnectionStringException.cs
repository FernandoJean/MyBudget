namespace MyBudget.Domain.Exceptions.Repositories
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// A connection string do Mysql não foi configurada corretamente.
    /// </summary>
    public sealed class MysqlConnectionStringException : ValidationException
    {
        /// <summary>
        /// A connection string do Mysql não foi configurada corretamente.
        /// </summary>
        public MysqlConnectionStringException() : base(string.Format(Resources.Exceptions.RepositoriesException.MysqlConnectionStringException))
        {
        }
    }
}
