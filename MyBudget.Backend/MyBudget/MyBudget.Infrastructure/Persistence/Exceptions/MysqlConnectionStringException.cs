using System.ComponentModel.DataAnnotations;

namespace MyBudget.Infrastructure.Persistence.Exceptions
{
    /// <summary>
    /// A connection string do Mysql não foi configurada corretamente.
    /// </summary>
    public sealed class MysqlConnectionStringException : ValidationException
    {
        private static readonly string DefaultMessage = Resources.Exceptions.RepositoriesException.MysqlConnectionStringException;

        /// <summary>
        /// A connection string do Mysql não foi configurada corretamente.
        /// </summary>
        public MysqlConnectionStringException() : base(DefaultMessage)
        {
        }
    }
}