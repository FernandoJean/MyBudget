export type ExpenseCategoryItem = {
  categoryName: string;
  total: number;
};

export type ExpensesByCategoryResponse = {
  startDate: string;
  endDate: string;
  categories: ExpenseCategoryItem[];
};
