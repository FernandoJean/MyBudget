import { GetIncomesParams, Income, IncomeInput } from "../types";
import {
  API_BASE_URL,
  handleApiNoContentResponse,
  handleApiResponse,
} from "../utils";

export async function createIncome(income: IncomeInput) {
  const response = await fetch(`${API_BASE_URL}/v1/incomes`, {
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
  const params = new URLSearchParams();
  params.append("periodType", periodType.toString());

  if (startDate) {
    params.append("startDate", startDate);
  }
  if (endDate) {
    params.append("endDate", endDate);
  }

  const response = await fetch(
    `${API_BASE_URL}/v1/incomes?${params.toString()}`
  );

  return handleApiResponse<Income[]>(response);
}

export async function deleteIncome(id: string) {
  const response = await fetch(`${API_BASE_URL}/v1/incomes/${id}`, {
    method: "DELETE",
  });

  return handleApiNoContentResponse(response);
}

export async function updateIncome(id: string, data: IncomeInput) {
  const response = await fetch(`${API_BASE_URL}/v1/incomes/${id}`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(data),
  });

  return handleApiNoContentResponse(response);
}
