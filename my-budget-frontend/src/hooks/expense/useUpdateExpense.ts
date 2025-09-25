import { useState, useCallback } from "react";
import { updateExpense } from "../../api";
import { ExpenseInput } from "../../types";

export function useUpdateExpense() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleUpdateExpense = useCallback(
    async (id: string, data: ExpenseInput): Promise<boolean> => {
      setLoading(true);
      setError(null);

      try {
        await updateExpense(id, data);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar despesa."
        );
        return false;
      } finally {
        setLoading(false);
      }
    },
    []
  );

  return {
    handleUpdateExpense,
    loading,
    error,
  };
}
