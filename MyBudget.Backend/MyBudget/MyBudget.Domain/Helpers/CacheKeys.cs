namespace MyBudget.Domain.Helpers
{
    public static class CacheKeys
    {
        public const string ExpenseAll = "Expense-All-{0}";
        public const string ExpenseById = "Expense-{0}-User-{1}";

        public const string CategoryAll = "Category-All-{0}";
        public const string CategoryById = "Category-{0}-User-{1}";

        public const string SubcategoryAll = "SubCategory-All-{0}";
        public const string SubcategoryById = "SubCategory-{0}-User-{1}";

        public const string IncomeAll = "Income-All-{0}";
        public const string IncomeById = "Income-{0}-User-{1}";

        public const string CashFlowAll = "CashFlow-All-{0}";
        public const string CashFlowById = "CashFlow-{0}-{1}";

        public const string SubCategoryByCategory = "SubCategory-ByCategory-{0}-User-{1}";

        public const string RecurringExpenseAll = "RecurringExpense-All-{0}";
        public const string RecurringExpenseById = "RecurringExpense-{0}-User-{1}";

        public const string PaymentCardAll = "PaymentCard-All-{0}";
        public const string PaymentCardById = "PaymentCard-{0}-User-{1}";
    }
}