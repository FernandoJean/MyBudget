import { GetIncomesParams, Income, IncomeInput } from "../types";
import { API_BASE_URL, handleApiResponse } from "../utils";

export async function createIncome(income: IncomeInput) {
  const response = await fetch(`${API_BASE_URL}/v1/income`, {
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
    `${API_BASE_URL}/v1/income?${params.toString()}`
  );

  return handleApiResponse<Income[]>(response);
}
