using System.ComponentModel.DataAnnotations;

namespace MyBudget.Infrastructure.Persistence.Exceptions
{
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
