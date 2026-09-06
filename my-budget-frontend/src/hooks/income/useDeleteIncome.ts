import { useCallback, useState } from "react";
import { deleteIncome as deleteIncomeApi } from "../../api";

export function useDeleteIncome() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const deleteIncome = useCallback(async (id: string): Promise<boolean> => {
    setIsLoading(true);
    setError(null);

    try {
      await deleteIncomeApi(id);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao excluir receita.",
      );

      return false;
    } finally {
      setIsLoading(false);
    }
  }, []);

  const clearError = useCallback(() => setError(null), []);

  return {
    deleteIncome,
    isLoading,
    error,
    clearError,
  };
}
