import {
  BurndownChartResponse,
  DailyData,
  ExpensesByCategoryResponse,
  ExpensesBySubcategoryResponse,
} from "../types";
import {
  handleApiResponse,
  API_BASE_URL,
  authenticatedFetch,
  buildQueryParams,
} from "../utils";

export async function getBurndownData(
  startDate?: string,
  endDate?: string,
  signal?: AbortSignal,
): Promise<DailyData[]> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/charts/burndown${buildQueryParams({ startDate, endDate })}`,
    { signal },
  );
  const result = await handleApiResponse<BurndownChartResponse>(response);
  return result.dailyData;
}

export async function getExpensesByCategoryData(
  startDate?: string,
  endDate?: string,
  signal?: AbortSignal,
): Promise<ExpensesByCategoryResponse> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/charts/expenses-by-category${buildQueryParams({ startDate, endDate })}`,
    { signal },
  );
  return handleApiResponse<ExpensesByCategoryResponse>(response);
}

export async function getExpensesBySubcategoryData(
  startDate?: string,
  endDate?: string,
  signal?: AbortSignal,
): Promise<ExpensesBySubcategoryResponse> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/charts/expenses-by-subcategory${buildQueryParams({ startDate, endDate })}`,
    { signal },
  );
  return handleApiResponse<ExpensesBySubcategoryResponse>(response);
}
