import { PaymentStatus } from "../enums";
import {
  Expense,
  ExpenseInput,
  GetExpensesParams,
  UpComingBills,
} from "../types";
import {
  handleApiNoContentResponse,
  handleApiResponse,
  authenticatedFetch,
  API_BASE_URL,
  buildQueryParams,
} from "../utils";

export async function createExpense(
  expense: ExpenseInput,
  signal?: AbortSignal,
): Promise<Expense> {
  const response = await authenticatedFetch(`${API_BASE_URL}/v1/expenses`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(expense),
    signal,
  });

  return handleApiResponse<Expense>(response);
}

export async function getExpenses(
  { periodType, startDate, endDate }: GetExpensesParams,
  signal?: AbortSignal,
): Promise<Expense[]> {
  const query = buildQueryParams({ periodType, startDate, endDate });

  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses${query}`,
    { signal },
  );

  return handleApiResponse<Expense[]>(response);
}

export async function deleteExpense(
  id: string,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses/${id}`,
    {
      method: "DELETE",
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}

export async function patchExpense(
  id: string,
  paymentStatus: PaymentStatus,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses/${id}/status`,
    {
      method: "PATCH",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ paymentStatus }),
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}

export async function updateExpense(
  id: string,
  data: ExpenseInput,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses/${id}`,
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

export async function getUpComingBills(
  signal?: AbortSignal,
): Promise<UpComingBills[]> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses/upcoming`,
    { signal },
  );

  return handleApiResponse<UpComingBills[]>(response);
}
