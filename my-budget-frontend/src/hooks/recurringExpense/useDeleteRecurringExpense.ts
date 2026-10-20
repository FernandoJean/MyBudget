import { useCallback, useState } from "react";
import { deleteRecurringExpenseApi } from "../../api";

export function useDeleteRecurringExpense() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const deleteRecurringExpense = useCallback(
    async (id: string): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await deleteRecurringExpenseApi(id);
        return true;
      } catch (err: unknown) {
        const message =
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao excluir conta fixa.";

        setError(message);
        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  return {
    deleteRecurringExpense,
    isLoading,
    error,
  };
}
