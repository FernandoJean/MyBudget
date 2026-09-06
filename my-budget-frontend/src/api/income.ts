import { GetIncomesParams, Income, IncomeInput } from "../types";
import {
  handleApiNoContentResponse,
  handleApiResponse,
  authenticatedFetch,
  API_BASE_URL,
  buildQueryParams,
} from "../utils";

export async function createIncome(
  income: IncomeInput,
  signal?: AbortSignal,
): Promise<string> {
  const response = await authenticatedFetch(`${API_BASE_URL}/v1/incomes`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(income),
    signal,
  });

  return handleApiResponse<string>(response);
}

export async function getIncomes(
  { periodType, startDate, endDate }: GetIncomesParams,
  signal?: AbortSignal,
): Promise<Income[]> {
  const query = buildQueryParams({ periodType, startDate, endDate });

  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/incomes${query}`,
    { signal },
  );

  return handleApiResponse<Income[]>(response);
}

export async function deleteIncome(
  id: string,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/incomes/${id}`,
    {
      method: "DELETE",
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}

export async function updateIncome(
  id: string,
  data: IncomeInput,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/incomes/${id}`,
    {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}
