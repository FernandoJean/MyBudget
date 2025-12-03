export type ExpenseCategoryItem = {
  categoryName: string;
  total: number;
};

export type ExpenseSubcategoryItem = {
  subcategoryName: string;
  total: number;
};

export type ExpensesByCategoryResponse = {
  startDate: string;
  endDate: string;
  categories: ExpenseCategoryItem[];
};

export type ExpensesBySubcategoryResponse = {
  startDate: string;
  endDate: string;
  subcategories: ExpenseSubcategoryItem[];
};

