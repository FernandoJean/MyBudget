import { IncomeInput } from "../types";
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
