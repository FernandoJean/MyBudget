import { PaymentStatus } from "../enums";
import {
  Expense,
  ExpenseInput,
  GetExpensesParams,
  UpComingBills,
} from "../types";
import {
  API_BASE_URL,
  handleApiNoContentResponse,
  handleApiResponse,
} from "../utils";

export async function createExpense(expense: ExpenseInput) {
  const response = await fetch(`${API_BASE_URL}/v1/expenses`, {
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
  const params = new URLSearchParams();
  params.append("periodType", periodType.toString());

  if (startDate) {
    params.append("startDate", startDate);
  }
  if (endDate) {
    params.append("endDate", endDate);
  }

  const response = await fetch(
    `${API_BASE_URL}/v1/expenses?${params.toString()}`
  );

  return handleApiResponse<Expense[]>(response);
}

export async function deleteExpense(id: string) {
  const response = await fetch(`${API_BASE_URL}/v1/expenses/${id}`, {
    method: "DELETE",
  });

  return handleApiNoContentResponse(response);
}

export async function patchExpense(id: string, paymentStatus: PaymentStatus) {
  const response = await fetch(`${API_BASE_URL}/v1/expenses/${id}/status`, {
    method: "PATCH",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({ paymentStatus: paymentStatus }),
  });

  return handleApiNoContentResponse(response);
}

export async function updateExpense(id: string, data: ExpenseInput) {
  const response = await fetch(`${API_BASE_URL}/v1/expenses/${id}`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(data),
  });

  return handleApiNoContentResponse(response);
}

export async function getUpComingBills(): Promise<UpComingBills[]> {
  const response = await fetch(`${API_BASE_URL}/v1/expenses/upcoming`);

  return handleApiResponse<UpComingBills[]>(response);
}
