namespace MyBudget.Repositories.Mysql
{
    public class MysqlConfiguration
    {
        public string ConnectionString { get; }

        public MysqlConfiguration(string connectionString)
        {
            ConnectionString = connectionString;
        }
    }
}
