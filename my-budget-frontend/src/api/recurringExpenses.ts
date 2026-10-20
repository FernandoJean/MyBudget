import {
  RecurringExpense,
  CreateRecurringExpenseDto,
  UpdateRecurringExpenseDto,
} from "../types";
import {
  handleApiNoContentResponse,
  handleApiResponse,
  authenticatedFetch,
  API_BASE_URL,
  buildQueryParams,
} from "../utils";

export async function getAllRecurringExpenses(
  signal?: AbortSignal,
): Promise<RecurringExpense[]> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/recurring-expenses`,
    { signal },
  );

  return handleApiResponse<RecurringExpense[]>(response);
}

export async function createRecurringExpenseApi(
  data: CreateRecurringExpenseDto,
  signal?: AbortSignal,
): Promise<string> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/recurring-expenses`,
    {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
      signal,
    },
  );

  return handleApiResponse<string>(response);
}

export async function updateRecurringExpenseApi(
  id: string,
  data: UpdateRecurringExpenseDto,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/recurring-expenses/${id}`,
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

export async function materializeRecurringExpensesApi(
  year: number,
  month: number,
  signal?: AbortSignal,
): Promise<void> {
  const query = buildQueryParams({ year, month });

  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/recurring-expenses/materialize${query}`,
    {
      method: "POST",
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}

export async function deleteRecurringExpenseApi(
  id: string,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/recurring-expenses/${id}`,
    {
      method: "DELETE",
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}
