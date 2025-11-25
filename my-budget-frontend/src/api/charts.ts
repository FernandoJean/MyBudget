import {
  BurndownChartResponse,
  DailyData,
  ExpensesByCategoryResponse,
} from "../types";
import { API_BASE_URL, handleApiResponse } from "../utils";

export async function getBurndownData(
  startDate?: string,
  endDate?: string
): Promise<DailyData[]> {
  const queryParams = new URLSearchParams();

  if (startDate) queryParams.append("startDate", startDate);
  if (endDate) queryParams.append("endDate", endDate);

  const response = await fetch(
    `${API_BASE_URL}/v1/charts/burndown?${queryParams.toString()}`,
    {
      method: "GET",
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  const result = await handleApiResponse<BurndownChartResponse>(response);

  return result.data;
}

export async function getExpensesByCategoryData(
  startDate?: string,
  endDate?: string
): Promise<ExpensesByCategoryResponse> {
  const queryParams = new URLSearchParams();

  if (startDate) queryParams.append("startDate", startDate);
  if (endDate) queryParams.append("endDate", endDate);

  const response = await fetch(
    `${API_BASE_URL}/v1/charts/expenses-by-category?${queryParams.toString()}`,
    {
      method: "GET",
      headers: {
        "Content-Type": "application/json",
      },
    }
  );

  const result = await handleApiResponse<ExpensesByCategoryResponse>(response);

  return result;
}
