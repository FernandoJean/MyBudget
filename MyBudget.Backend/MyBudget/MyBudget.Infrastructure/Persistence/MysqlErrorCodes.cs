namespace MyBudget.Infrastructure.Persistence
{
    public static class MysqlErrorCodes
    {
        public const int DuplicateEntry = 1062;
        public const int EntityWithRelationsException = 1451;
        public const int ForeignKeyConstraint = 1452;
    }
}
