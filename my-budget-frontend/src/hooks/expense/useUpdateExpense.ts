import { useState } from "react";
import { updateExpense } from "../../api";
import { ExpenseInput } from "../../types";

export function useUpdateExpense() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleUpdateExpense(id: string, data: ExpenseInput) {
    setLoading(true);
    setError(null);

    try {
      await updateExpense(id, data);
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao atualizar despesa.");
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    handleUpdateExpense,
    loading,
    error,
  };
}
