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

export async function createExpense(expense: ExpenseInput): Promise<Expense> {
  const response = await authenticatedFetch(`${API_BASE_URL}/v1/expenses`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(expense),
  });

  return handleApiResponse<Expense>(response);
}

export async function getExpenses({
  periodType,
  startDate,
  endDate,
}: GetExpensesParams): Promise<Expense[]> {
  const query = buildQueryParams({ periodType, startDate, endDate });

  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses${query}`,
  );

  return handleApiResponse<Expense[]>(response);
}

export async function deleteExpense(id: string): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses/${id}`,
    {
      method: "DELETE",
    },
  );

  return handleApiNoContentResponse(response);
}

export async function patchExpense(
  id: string,
  paymentStatus: PaymentStatus,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses/${id}/status`,
    {
      method: "PATCH",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ paymentStatus }),
    },
  );

  return handleApiNoContentResponse(response);
}

export async function updateExpense(
  id: string,
  data: ExpenseInput,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses/${id}`,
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

export async function getUpComingBills(): Promise<UpComingBills[]> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/expenses/upcoming`,
  );

  return handleApiResponse<UpComingBills[]>(response);
}
