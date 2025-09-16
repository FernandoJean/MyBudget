export type SortByExpenses =
  | "date"
  | "description"
  | "amount"
  | "subCategoryName"
  | "paymentStatus";

export type SortDirection = "asc" | "desc";

export type SortByIncomes = "description" | "amount" | "date";

export type SortByCategories = "name";

export type SortBySubcategories = "name" | "categoryName";
