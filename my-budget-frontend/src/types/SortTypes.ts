export type SortByExpenses =
  | "transactionDate"
  | "description"
  | "amount"
  | "subcategoryName"
  | "paymentMethod"
  | "paymentStatus"
  | "dueDate";

export type SortDirection = "asc" | "desc";

export type SortByIncomes = "description" | "amount" | "transactionDate";

export type SortByCategories = "name";

export type SortBySubcategories = "name" | "categoryName";

export type SortByPaymentCards = "name" | "color" | "isActive";
