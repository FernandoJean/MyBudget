import { useState } from "react";
import { createExpense } from "../api/expenses";
import { ExpenseInput } from "../types/Expense";

export function useCreateExpense() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function submitExpense(data: ExpenseInput) {
    setLoading(true);
    setError(null);

    try {
      const result = await createExpense(data);
      return result;
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao criar despesa.");
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    submitExpense,
    loading,
    error,
  };
}
