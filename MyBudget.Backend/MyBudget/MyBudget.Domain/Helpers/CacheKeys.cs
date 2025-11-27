namespace MyBudget.Domain.Helpers
{
    public static class CacheKeys
    {
        public const string Expense = "Expense-All";
        public const string ExpenseKey = "Expense-{0}";

        public const string Category = "Category-All";
        public const string CategoryKey = "Category-{0}";

        public const string Subcategory = "SubCategory-All";
        public const string SubcategoryKey = "SubCategory-{0}";

        public const string Income = "Income-All";
        public const string IncomeKey = "Income-{0}";

        public const string CashFlow = "CashFlow-All";
        public const string CashFlowKey = "CashFlow-{0}";

        public const string SubCategoryByCategory = "SubCategory-ByCategory-{0}";
    }
}