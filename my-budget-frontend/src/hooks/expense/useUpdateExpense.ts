import { useState, useCallback } from "react";
import { updateExpense as updateExpenseApi } from "../../api";
import { ExpenseInput } from "../../types";

export function useUpdateExpense() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const updateExpense = useCallback(
    async (id: string, data: ExpenseInput): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await updateExpenseApi(id, data);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar despesa.",
        );
        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  const clearError = useCallback(() => setError(null), []);

  return {
    updateExpense,
    isLoading,
    error,
    clearError,
  };
}
