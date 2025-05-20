import { API_BASE_URL } from "../utils/constants";
import { ExpenseInput } from "../types/Expense";

export async function createExpense(expense: ExpenseInput) {
  const response = await fetch(`${API_BASE_URL}/v1/expense`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(expense),
  });

  if (!response.ok) {
    const contentType = response.headers.get("Content-Type");

    if (contentType?.includes("application/json")) {
      const errorData = await response.json();
      const errorMessage =
        errorData?.message ??
        JSON.stringify(errorData) ??
        "Erro desconhecido ao criar despesa.";
      throw new Error(errorMessage);
    } else {
      const text = await response.text();
      throw new Error(text || "Erro desconhecido ao criar despesa.");
    }
  }

  return response.json();
}
