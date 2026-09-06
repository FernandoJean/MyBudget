import { useCallback, useState } from "react";
import { createExpense as createExpenseApi } from "../../api";
import { ExpenseInput } from "../../types";

export function useCreateExpense() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const createExpense = useCallback(async (data: ExpenseInput) => {
    setIsLoading(true);
    setError(null);

    try {
      const result = await createExpenseApi(data);
      return result;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao criar despesa.",
      );

      return null;
    } finally {
      setIsLoading(false);
    }
  }, []);

  const clearError = useCallback(() => setError(null), []);

  return {
    createExpense,
    isLoading,
    error,
    clearError,
  };
}
