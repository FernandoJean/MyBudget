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

export type EnrichedCategoryItem = {
  categoryName: string;
  total: number;
  percent: number;
};

export type CategoryTooltipPayloadItem = {
  name: string;
  value: number;
  payload: EnrichedCategoryItem;
};

export type CategoryCustomTooltipProps = {
  active?: boolean;
  payload?: CategoryTooltipPayloadItem[];
};

export type EnrichedSubcategoryItem = {
  subcategoryName: string;
  total: number;
  percent: number;
};

export type SubcategoryTooltipPayloadItem = {
  name: string;
  value: number;
  payload: EnrichedSubcategoryItem;
};

export type SubcategoryCustomTooltipProps = {
  active?: boolean;
  payload?: SubcategoryTooltipPayloadItem[];
};
