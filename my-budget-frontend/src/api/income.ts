import { GetIncomesParams, Income, IncomeInput } from "../types";
import {
  handleApiNoContentResponse,
  handleApiResponse,
  authenticatedFetch,
  API_BASE_URL,
  buildQueryParams,
} from "../utils";

export async function createIncome(income: IncomeInput): Promise<string> {
  const response = await authenticatedFetch(`${API_BASE_URL}/v1/incomes`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(income),
  });

  return handleApiResponse<string>(response);
}

export async function getIncomes({
  periodType,
  startDate,
  endDate,
}: GetIncomesParams): Promise<Income[]> {
  const query = buildQueryParams({ periodType, startDate, endDate });

  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/incomes${query}`,
  );

  return handleApiResponse<Income[]>(response);
}

export async function deleteIncome(id: string): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/incomes/${id}`,
    {
      method: "DELETE",
    },
  );

  return handleApiNoContentResponse(response);
}

export async function updateIncome(
  id: string,
  data: IncomeInput,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/incomes/${id}`,
    {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
    },
  );

  return handleApiNoContentResponse(response);
}
