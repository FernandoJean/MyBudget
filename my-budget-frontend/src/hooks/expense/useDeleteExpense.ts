import { useCallback, useState } from "react";
import { deleteExpense as deleteExpenseApi } from "../../api";

export function useDeleteExpense() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const deleteExpense = useCallback(async (id: string): Promise<boolean> => {
    setIsLoading(true);
    setError(null);

    try {
      await deleteExpenseApi(id);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao excluir despesa.",
      );

      return false;
    } finally {
      setIsLoading(false);
    }
  }, []);

  const clearError = useCallback(() => setError(null), []);

  return {
    deleteExpense,
    isLoading,
    error,
    clearError,
  };
}
