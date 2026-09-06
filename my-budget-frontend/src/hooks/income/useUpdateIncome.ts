import { useState, useCallback } from "react";
import { updateIncome as updateIncomeApi } from "../../api";
import { IncomeInput } from "../../types";

export function useUpdateIncome() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const updateIncome = useCallback(
    async (id: string, data: IncomeInput): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await updateIncomeApi(id, data);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar receita.",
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
    updateIncome,
    isLoading,
    error,
    clearError,
  };
}
